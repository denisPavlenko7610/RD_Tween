#if UNITY_INCLUDE_TESTS
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace RD.Tween.Tests
{
	public sealed class TweenPlayerLoopRegressionTests
	{
		private TweenManager _manager;
		private float _value;

		[SetUp]
		public void SetUp()
		{
			_manager = new TweenManager();
			_value = 0f;
		}

		[TearDown]
		public void TearDown() => _manager.Dispose();

		[UnityTest]
		public IEnumerator SequenceAndStandaloneAdvanceThroughActualPlayerLoop()
		{
			List<float> values = new List<float>();
			float previousCapture = -1f;
			TweenSequence sequence = _manager.Sequence().Append(Child(10f, 0.08f))
				.Append(_manager.To(this, () => previousCapture = _value, value => _value = value, 20f, 0.08f, false)
					.SetEase(EaseType.Linear));

			sequence.SetLoops(2, TweenLoopType.Yoyo).OnUpdate(() => values.Add(_value)).Play();
			yield return WaitFor(() => sequence.IsComplete);

			Assert.That(values.Count, Is.GreaterThan(1));
			Assert.That(previousCapture, Is.EqualTo(10f));
			Assert.That(_value, Is.Zero);
			sequence.Restart();
			yield return WaitFor(() => sequence.Elapsed > 0d);
			Assert.That(sequence.IsPlaying, Is.True);
		}

		[UnityTest]
		public IEnumerator ScaledClockStallsButUnscaledLateClockFinishes()
		{
			float originalScale = Time.timeScale;
			try
			{
				Time.timeScale = 0f;
				TweenCore normal = Child(10f, 0.04f).Play();
				TweenCore late = Child(10f, 0.04f).SetUpdate(TweenUpdateType.Late, unscaledTime: true).Play();
				TweenCore fixedTween = Child(10f, 0.04f).SetUpdate(TweenUpdateType.Fixed, unscaledTime: true).Play();
				yield return WaitFor(() => late.IsComplete);
				Assert.That(normal.Elapsed, Is.Zero);
				Assert.That(fixedTween.Elapsed, Is.Zero);

				Time.timeScale = 1f;
				yield return WaitFor(() => fixedTween.IsComplete && normal.IsComplete);
			}
			finally
			{
				Time.timeScale = originalScale;
			}
		}

		[Test]
		public void OnStartCompleteAndKillWithCompletionCannotLeaveOuterTickRunning()
		{
			int updates = 0;
			TweenCore first = Child(10f).OnUpdate(() => updates++);
			first.OnStart(() => first.Complete()).Play();
			Step(0.4f);
			Assert.That(first.IsComplete, Is.True);
			Assert.That(_value, Is.EqualTo(10f));
			Assert.That(updates, Is.Zero);
			TweenCore second = Child(20f);
			int kills = 0;
			second.OnStart(() => second.Kill(complete: true)).OnKill(() => kills++).Play();
			Step(0.4f);
			Assert.That(second.IsKilled, Is.True);
			Assert.That(_value, Is.EqualTo(20f));
			Assert.That(kills, Is.EqualTo(1));
		}

		[Test]
		public void FinalUpdateCanPauseAndOnCompleteCanRestartWithoutLosingRegistration()
		{
			int updates = 0;
			int completions = 0;
			TweenCore tween = Child(10f);
			tween.OnUpdate(() =>
			{
				if (++updates == 1)
				{
					tween.Pause();
				}
			}).OnComplete(() =>
			{
				if (++completions == 1)
				{
					tween.Restart();
				}
			}).Play();

			Step(2f);
			Assert.That(tween.IsPaused, Is.True);
			Assert.That(completions, Is.Zero);
			tween.Resume();
			Step(1f);
			Assert.That(tween.IsPlaying, Is.True);
			Assert.That(tween.Elapsed, Is.Zero);
			Assert.That(_manager.ActiveCount(), Is.EqualTo(1));
			Step(1f);
			Assert.That(completions, Is.EqualTo(2));
			Assert.That(_manager.ActiveCount(), Is.Zero);
		}

		[Test]
		public void TweenCreatedFromCallbackBeginsOnNextPassAndDisposeStopsRemainingWork()
		{
			TweenCore pending = null;
			TweenCore existing = Child(10f).Play();
			TweenCore trigger = Child(1f);
			trigger.OnStart(() =>
			{
				pending = Child(2f).Play();
				Assert.That(_manager.Pause(this), Is.EqualTo(3));
				pending.Resume();
			}).Play();

			Step(0.5f);
			Assert.That(pending.Elapsed, Is.Zero);
			Assert.That(existing.IsPaused && trigger.IsPaused, Is.True);
			pending.OnUpdate(_manager.Dispose);
			pending.OnKill(() => Assert.Throws<ObjectDisposedException>(() => _manager.Sequence()));
			Step(0.5f);
			_manager.Dispose();
			Assert.That(existing.IsKilled && pending.IsKilled && trigger.IsKilled, Is.True);
			Assert.That(_manager.ActiveCount(), Is.Zero);
			Assert.Throws<ObjectDisposedException>(() => Child(5f));
			Assert.Throws<ObjectDisposedException>(() => new TweenSequence { Manager = _manager }.Play());
		}

		[TestCase("start")]
		[TestCase("complete")]
		[TestCase("kill")]
		[TestCase("getter")]
		[TestCase("setter")]
		public void DisposeFromUserCodeStopsOtherTweens(string phase)
		{
			TweenCore other = Child(10f).Play();
			TweenCore tween = _manager.To(this, () =>
			{
				if (phase == "getter")
				{
					_manager.Dispose();
				}

				return 0f;
			}, _ =>
			{
				if (phase == "setter")
				{
					_manager.Dispose();
				}
			}, 1f, 1f, false);

			switch (phase)
			{
				case "start":
					tween.OnStart(_manager.Dispose);
					break;
				case "complete":
					tween.OnComplete(_manager.Dispose);
					break;
				case "kill":
					tween.OnKill(_manager.Dispose);
					break;
			}

			tween.Play();
			if (phase == "kill")
			{
				tween.Kill();
			}
			else
			{
				Step(2f);
			}

			Assert.That(_manager.IsDisposed && other.IsKilled, Is.True);
			Assert.That(tween.State, Is.EqualTo(phase == "complete" ? TweenState.Completed : TweenState.Killed));
			Assert.That(_manager.ActiveCount(), Is.Zero);
		}

		[UnityTest]
		public IEnumerator DestroyedTargetsKillPausedPlayingAndNestedOwners()
		{
			GameObject owner = new GameObject("Tween owner");
			TweenCore paused = _manager.To(owner, () => 0f, _ => { }, 1f, 1f).Pause().SetTarget(this);
			TweenCore playing = _manager.To(owner, () => 0f, _ => { }, 1f, 1f);
			TweenCore child = _manager.To(owner, () => 0f, _ => { }, 1f, 1f, false);
			TweenCore sequence = _manager.Sequence().Append(_manager.Sequence().Append(child)).Play();

			Object.Destroy(owner);
			yield return WaitFor(() => paused.IsKilled && playing.IsKilled && sequence.IsKilled);
			Assert.That(child.IsKilled, Is.True);
			Assert.That(_manager.ActiveCount(), Is.Zero);
		}

		[UnityTest]
		public IEnumerator FixedTweenLosesDestroyedTargetWhilePhysicsClockIsStopped()
		{
			GameObject owner = new GameObject("Fixed tween owner");
			float originalScale = Time.timeScale;
			try
			{
				Time.timeScale = 0f;
				TweenCore tween = _manager.To(owner, () => 0f, _ => { }, 1f, 1f, false)
					.SetUpdate(TweenUpdateType.Fixed, unscaledTime: true).Play().Pause();
				Object.Destroy(owner);
				yield return WaitFor(() => tween.IsKilled);
				Assert.That(_manager.ActiveCount(), Is.Zero);
			}
			finally
			{
				Time.timeScale = originalScale;
				if (owner != null)
				{
					Object.Destroy(owner);
				}
			}
		}

		[UnityTest]
		public IEnumerator DestroyingRunnerDisposesOnlyItsManager()
		{
			HashSet<TweenRunner> oldRunners = new HashSet<TweenRunner>(Object.FindObjectsByType<TweenRunner>(FindObjectsInactive.Include, FindObjectsSortMode.None));
			TweenCore tween = Child(1f).Play();
			TweenRunner runner = Array.Find(Object.FindObjectsByType<TweenRunner>(FindObjectsInactive.Include, FindObjectsSortMode.None),
				item => !oldRunners.Contains(item));
			Assert.That(runner, Is.Not.Null);

			using TweenManager otherManager = new TweenManager();
			TweenCore other = otherManager.To(this, () => 0f, _ => { }, 1f, 10f);
			bool finished = false;
			ObserveCompletion(tween, () => finished = true);
			Object.Destroy(runner.gameObject);

			yield return WaitFor(() => finished);
			Assert.That(_manager.IsDisposed && tween.IsKilled, Is.True);
			Assert.That(other.IsActive && !otherManager.IsDisposed, Is.True);
		}

		[UnityTest]
		public IEnumerator MultipleAwaitersObserveCompletionDespiteImmediateRestart()
		{
			TweenCore tween = Child(1f, 0.05f);
			int waits = 0;
			int completions = 0;
			tween.OnComplete(() =>
			{
				if (++completions == 1)
				{
					tween.Restart().SetSpeed(0f);
				}
			}).Play();

			ObserveCompletion(tween, () => waits++);
			ObserveCompletion(tween, () => waits++);
			yield return WaitFor(() => waits == 2);
			Assert.That(tween.IsPlaying, Is.True);
			Assert.That(completions, Is.EqualTo(1));
		}

		[UnityTest]
		public IEnumerator WaiterCancellationDoesNotStopTweenAndOtherWaitersObserveDisposeOrKill()
		{
			TweenCore tween = Child(1f).SetLoops(-1).SetSpeed(0f).Play();
			using CancellationTokenSource cancelled = new CancellationTokenSource();
			using CancellationTokenSource cancelledBefore = new CancellationTokenSource();
			int cancellations = 0;
			int terminals = 0;
			cancelledBefore.Cancel();
			ObserveCompletion(tween, () => terminals++, cancelled.Token, () => cancellations++);
			ObserveCompletion(tween, () => terminals++, cancelledBefore.Token, () => cancellations++);
			ObserveCompletion(tween, () => terminals++);
			cancelled.Cancel();
			yield return WaitFor(() => cancellations == 2);
			Assert.That(tween.IsPlaying, Is.True);
			tween.Kill();
			yield return WaitFor(() => terminals == 1);

			TweenCore idle = Child(1f);
			ObserveLoops(idle, () => terminals++);
			_manager.Dispose();
			yield return WaitFor(() => terminals == 2);
			Assert.That(idle.IsKilled, Is.True);
		}

		[Test]
		public void LargeStepTraversesMultipleSequenceItemsAndLoops()
		{
			TweenCore sequence = _manager.Sequence().Append(Child(10f)).Append(Child(20f))
				.SetLoops(5, TweenLoopType.Yoyo).Play();
			Step(7.5f);
			Assert.That(sequence.LoopsDone, Is.EqualTo(3));
			Assert.That(_value, Is.EqualTo(5f));
			Step(200f);
			Assert.That(sequence.IsComplete, Is.True);
			Assert.That(_value, Is.EqualTo(20f));
		}

		private PropertyTween<float> Child(float end, float duration = 1f) =>
			_manager.To(this, () => _value, value => _value = value, end, duration, false).SetEase(EaseType.Linear);

		private void Step(float delta) => _manager.Update(TweenUpdateType.Normal, delta, delta);

		private static IEnumerator WaitFor(Func<bool> condition)
		{
			const float timeout = 5f;
			float deadline = Time.realtimeSinceStartup + timeout;
			while (!condition() && Time.realtimeSinceStartup < deadline)
			{
				yield return null;
			}

			Assert.That(condition(), Is.True);
		}

		private static async void ObserveCompletion(TweenCore tween, Action finished, CancellationToken token = default,
			Action cancelled = null)
		{
			try
			{
				await tween.WaitForCompletionAsync(token);
				finished();
			}
			catch (OperationCanceledException) when (token.IsCancellationRequested)
			{
				cancelled?.Invoke();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		private static async void ObserveLoops(TweenCore tween, Action finished)
		{
			try
			{
				await tween.WaitForLoopsAsync(100);
				finished();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
	}
}
#endif
