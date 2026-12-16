#if UNITY_INCLUDE_TESTS
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace RD.Tween.Tests
{
	public sealed class TweenCoreTests
	{
		private readonly List<string> _events = new();

		[TearDown]
		public void TearDown()
		{
			_events.Clear();
		}

		[Test]
		public void NewTween_HasDocumentedDefaults()
		{
			ProbeTween tween = new ProbeTween();

			Assert.That(tween.State, Is.EqualTo(TweenState.Idle));
			Assert.That(tween.Speed, Is.EqualTo(1f).Within(0.0001f));
			Assert.That(tween.Loops, Is.EqualTo(1));
			Assert.That(tween.LoopsDone, Is.EqualTo(0));
			Assert.That(tween.LoopType, Is.EqualTo(TweenLoopType.Restart));
			Assert.That(tween.UpdateType, Is.EqualTo(TweenUpdateType.Normal));
			Assert.IsFalse(tween.IsUnscaledTime);
			Assert.IsFalse(tween.IsPlaying);
			Assert.IsFalse(tween.IsKilled);
			Assert.IsFalse(tween.IsActive);
			Assert.IsNull(tween.Target);
			Assert.IsNull(tween.Id);
			Assert.That(tween.Elapsed, Is.EqualTo(0d));
			Assert.That(tween.TotalDuration, Is.EqualTo(1d));
			Assert.That(tween.NormalizedPosition, Is.EqualTo(0f).Within(0.0001f));
		}

		[Test]
		public void TotalDuration_CombinesDelayAndLoopRepetitions()
		{
			ProbeTween tween = (ProbeTween)new ProbeTween()
				.SetDelay(1f)
				.SetLoops(3);

			Assert.That(tween.TotalDuration, Is.EqualTo(4d));
		}

		[Test]
		public void TotalDuration_WithInfiniteLoops_IsPositiveInfinity()
		{
			ProbeTween tween = (ProbeTween)new ProbeTween().SetLoops(-1);

			Assert.That(tween.TotalDuration, Is.EqualTo(double.PositiveInfinity));
		}

		[Test]
		public void SetDelay_NonFiniteOrNegativeValue_ThrowsArgumentOutOfRange()
		{
			ProbeTween tween = new ProbeTween();

			Assert.Throws<ArgumentOutOfRangeException>(() => tween.SetDelay(-0.1f));
			Assert.Throws<ArgumentOutOfRangeException>(() => tween.SetDelay(float.NaN));
			Assert.Throws<ArgumentOutOfRangeException>(() => tween.SetDelay(float.PositiveInfinity));
		}

		[TestCase(-0.001f)]
		[TestCase(float.NaN)]
		[TestCase(float.PositiveInfinity)]
		public void SetSpeed_InvalidValue_ThrowsArgumentOutOfRange(float speed)
		{
			ProbeTween tween = new ProbeTween();

			Assert.Throws<ArgumentOutOfRangeException>(() => tween.SetSpeed(speed));
		}

		[Test]
		public void SetSpeed_Zero_IsAllowed()
		{
			ProbeTween tween = (ProbeTween)new ProbeTween().SetSpeed(0f);

			Assert.That(tween.Speed, Is.EqualTo(0f).Within(0.0001f));
		}

		[Test]
		public void SetLoops_Zero_ThrowsArgumentOutOfRange()
		{
			ProbeTween tween = new ProbeTween();

			ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
				() => tween.SetLoops(0)
			);

			Assert.That(exception.Message, Does.Contain("positive or -1"));
		}

		[Test]
		public void SetLoops_UndefinedLoopType_ThrowsArgumentOutOfRange()
		{
			ProbeTween tween = new ProbeTween();

			Assert.Throws<ArgumentOutOfRangeException>(
				() => tween.SetLoops(2, (TweenLoopType)99)
			);
		}

		[Test]
		public void SetUpdate_UndefinedUpdateType_ThrowsArgumentOutOfRange()
		{
			ProbeTween tween = new ProbeTween();

			Assert.Throws<ArgumentOutOfRangeException>(
				() => tween.SetUpdate((TweenUpdateType)99)
			);
		}

		[Test]
		public void SetUpdate_WithOnlyUnscaledTime_UsesNormalUpdate()
		{
			ProbeTween tween = (ProbeTween)new ProbeTween().SetUpdate(unscaledTime: true);

			Assert.That(tween.UpdateType, Is.EqualTo(TweenUpdateType.Normal));
			Assert.IsTrue(tween.IsUnscaledTime);
		}

		[Test]
		public void Callbacks_NullCallback_ThrowsArgumentNull()
		{
			ProbeTween tween = new ProbeTween();

			Assert.Throws<ArgumentNullException>(() => tween.OnStart(null));
			Assert.Throws<ArgumentNullException>(() => tween.OnUpdate(null));
			Assert.Throws<ArgumentNullException>(() => tween.OnComplete(null));
			Assert.Throws<ArgumentNullException>(() => tween.OnKill(null));
		}

		[Test]
		public void Goto_NonFiniteTime_ThrowsArgumentOutOfRange()
		{
			ProbeTween tween = new ProbeTween();

			Assert.Throws<ArgumentOutOfRangeException>(() => tween.Goto(float.NaN));
			Assert.Throws<ArgumentOutOfRangeException>(() => tween.Goto(float.NegativeInfinity));
		}

		[Test]
		public void Goto_ClampsTimeToDuration_AndLeavesTweenPaused()
		{
			ProbeTween tween = new ProbeTween();

			tween.Goto(42f);

			Assert.That(tween.Evaluations, Is.EqualTo(new[] { 1f }).Within(0.0001f));
			Assert.That(tween.Elapsed, Is.EqualTo(1d));
			Assert.That(tween.LoopsDone, Is.EqualTo(1));
			Assert.That(tween.State, Is.EqualTo(TweenState.Paused));
		}

		[Test]
		public void Goto_AddsConfiguredDelayToElapsed()
		{
			ProbeTween tween = (ProbeTween)new ProbeTween().SetDelay(2f);

			tween.Goto(0.25f);

			Assert.That(tween.Elapsed, Is.EqualTo(2.25d));
			Assert.That(tween.Evaluations, Is.EqualTo(new[] { 0.25f }).Within(0.0001f));
		}

		[Test]
		public void GotoNormalized_ClampsPositionIntoUnitRange()
		{
			ProbeTween tween = new ProbeTween();

			tween.GotoNormalized(-2f);
			Assert.That(tween.Evaluations[0], Is.EqualTo(0f).Within(0.0001f));

			tween.GotoNormalized(3f);
			Assert.That(tween.Evaluations[1], Is.EqualTo(1f).Within(0.0001f));
		}

		[Test]
		public void Complete_FromIdle_RunsStartThenComplete_AndMarksCompleted()
		{
			ProbeTween tween = CreateRecordingTween();

			tween.Complete();

			Assert.That(_events, Is.EqualTo(new[] { "start", "complete" }));
			Assert.IsTrue(tween.IsComplete);
			Assert.That(tween.Elapsed, Is.EqualTo(1d));
			Assert.That(tween.LoopsDone, Is.EqualTo(1));
			Assert.That(tween.Evaluations[^1], Is.EqualTo(1f).Within(0.0001f));
		}

		[Test]
		public void Complete_SecondCall_DoesNotRepeatCallbacks()
		{
			ProbeTween tween = CreateRecordingTween();

			tween.Complete();
			tween.Complete();

			Assert.That(_events, Has.Count.EqualTo(2));
		}

		[Test]
		public void Kill_StopsTween_AndFiresKillOnlyOnce()
		{
			ProbeTween tween = CreateRecordingTween();

			tween.Kill();
			tween.Kill();

			Assert.That(_events, Is.EqualTo(new[] { "kill" }));
			Assert.IsTrue(tween.IsKilled);
			Assert.IsFalse(tween.IsActive);
		}

		[Test]
		public void Kill_WithCompletion_RunsFullLifecycleOrder()
		{
			ProbeTween tween = CreateRecordingTween();

			tween.Kill(complete: true);

			Assert.That(_events, Is.EqualTo(new[] { "start", "complete", "kill" }));
			Assert.IsTrue(tween.IsKilled);
		}

		[Test]
		public void Rewind_ResetsProgress_AndUnlocksConfiguration()
		{
			ProbeTween tween = CreateRecordingTween();
			tween.Complete();

			tween.Rewind();

			Assert.IsTrue(tween.IsPaused);
			Assert.That(tween.Elapsed, Is.EqualTo(0d));
			Assert.That(tween.LoopsDone, Is.EqualTo(0));
			Assert.DoesNotThrow(() => tween.SetDelay(0.5f));
		}

		[Test]
		public void Completion_WithYoyoLoops_EndsBackAtTheStartValue()
		{
			ProbeTween yoyo = (ProbeTween)new ProbeTween().SetLoops(2, TweenLoopType.Yoyo);
			ProbeTween restart = (ProbeTween)new ProbeTween().SetLoops(2, TweenLoopType.Restart);

			yoyo.Complete();
			restart.Complete();

			Assert.That(yoyo.Evaluations[^1], Is.EqualTo(0f).Within(0.0001f));
			Assert.That(restart.Evaluations[^1], Is.EqualTo(1f).Within(0.0001f));
		}

		[Test]
		public void Configuration_AfterPlaybackStarted_ThrowsInvalidOperation()
		{
			ProbeTween tween = new ProbeTween();
			tween.Goto(0.5f);

			Assert.Throws<InvalidOperationException>(() => tween.SetDelay(1f));
			Assert.Throws<InvalidOperationException>(() => tween.SetLoops(2));
			Assert.Throws<InvalidOperationException>(() => tween.SetUpdate(TweenUpdateType.Fixed));
		}

		[Test]
		public void Configuration_AfterKill_ThrowsInvalidOperation()
		{
			ProbeTween tween = new ProbeTween();
			tween.Kill();

			Assert.Throws<InvalidOperationException>(() => tween.SetDelay(1f));
			Assert.Throws<InvalidOperationException>(() => tween.SetTarget(this));
			Assert.Throws<InvalidOperationException>(() => tween.SetId("probe"));
		}

		[Test]
		public void Goto_DestroyedUnityTarget_ThrowsMissingReference()
		{
			GameObject owner = new GameObject("TweenProbeOwner");
			ProbeTween tween = new ProbeTween(owner);
			Object.DestroyImmediate(owner);

			Assert.Throws<MissingReferenceException>(() => tween.Goto(0.5f));
		}

		private ProbeTween CreateRecordingTween()
		{
			return (ProbeTween)new ProbeTween()
				.OnStart(() => _events.Add("start"))
				.OnComplete(() => _events.Add("complete"))
				.OnKill(() => _events.Add("kill"));
		}

		private sealed class ProbeTween : TweenCore
		{
			private readonly List<float> _evaluations = new();

			public ProbeTween(object target = null)
				: base(target)
			{
			}

			public override float Duration => 1f;

			public IReadOnlyList<float> Evaluations => _evaluations;

			protected override void PrepareTween()
			{
			}

			protected override void EvaluateTween(float normalizedPosition)
			{
				_evaluations.Add(normalizedPosition);
			}
		}
	}
}
#endif
