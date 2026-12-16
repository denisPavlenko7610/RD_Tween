#if UNITY_INCLUDE_TESTS
using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace RD.Tween.Tests
{
	public sealed class TweenLifecycleRegressionTests
	{
		[Test]
		public void EditModeRegistrationFailureLeavesIdle()
		{
			using TweenManager manager = new TweenManager();
			TweenCore tween = manager.To(this, () => 0f, _ => { }, 1f, 1f, false);
			Assert.Throws<InvalidOperationException>(() => tween.Play());
			Assert.Throws<InvalidOperationException>(() => tween.Goto(0.2f, play: true));
			Assert.That(tween.State, Is.EqualTo(TweenState.Idle));
			Assert.That(tween.Elapsed, Is.Zero);
			Assert.That(manager.ActiveCount(), Is.Zero);
			tween.Goto(0.2f);
			Assert.That(tween.IsPaused, Is.True);
			Assert.That(manager.Kill(this), Is.EqualTo(1));
		}

		[Test]
		public void CompleteWithoutCallbacksAndSeekAreSilentAndRestartReusesCapturedBaseline()
		{
			using TweenManager manager = new TweenManager();
			int callbacks = 0;
			float value = 2f;
			PropertyTween<float> tween = manager.To(this, () => value, next => value = next, 5f, 1f, false);
			tween.OnStart(() => callbacks++).OnUpdate(() => callbacks++).OnComplete(() => callbacks++);
			tween.Goto(0.4f).Complete(withCallbacks: false).Rewind();
			Assert.That(callbacks, Is.Zero);
			tween.From(5f).SetRelative();
			tween.Complete();
			Assert.That(value, Is.EqualTo(10f));
			Assert.That(callbacks, Is.EqualTo(2));
		}

		[Test]
		public void GetterKillPreventsSetterAndSetterKillCannotBeOverwrittenByCompletion()
		{
			using TweenManager manager = new TweenManager();
			TweenCore tween = null;
			int writes = 0;
			tween = manager.To(this, () => { tween.Kill(); return 0f; }, _ => writes++, 1f, 1f, false);
			tween.Complete();
			Assert.That(tween.IsKilled, Is.True);
			Assert.That(writes, Is.Zero);
			tween = manager.To(this, () => 0f, _ => tween.Kill(), 1f, 1f, false);
			tween.Goto(0.5f);
			Assert.That(tween.IsKilled, Is.True);
		}

		[Test]
		public void GetterSetterAndRelativeFailuresAreTerminalAndNonFiniteValuesNeverReachSetter()
		{
			using TweenManager manager = new TweenManager();
			int writes = 0;
			PropertyTween<float> tween = manager.To(this, () => float.NaN, _ => writes++, 1f, 1f, false);
			Assert.Throws<ArgumentOutOfRangeException>(() => tween.From(float.PositiveInfinity));
			Assert.Throws<ArgumentOutOfRangeException>(() => tween.Goto(0f));
			Assert.That(tween.IsKilled, Is.True);

			PropertyTween<float> relative = manager.To(this, () => float.MaxValue, _ => writes++, float.MaxValue, 1f, false)
				.SetRelative();
			Assert.Throws<ArgumentOutOfRangeException>(() => relative.Complete());
			Assert.That(writes, Is.Zero);

			PropertyTween<float> setterFailure = manager.To(this, () => 0f, _ => throw new InvalidOperationException("setter"), 1f, 1f, false);
			Assert.Throws<InvalidOperationException>(() => setterFailure.Complete());
			Assert.That(setterFailure.IsKilled, Is.True);
		}

		[Test]
		public void SubscribersAreIsolatedAndAddedSubscriberRunsOnNextNotification()
		{
			using TweenManager manager = new TweenManager();
			TweenCore tween = manager.To(this, () => 0f, _ => { }, 1f, 1f, false);
			int called = 0;
			Action callback = () => throw new InvalidOperationException("isolated subscriber");
			callback += () => { called++; tween.OnComplete(() => called += 10); };
			tween.OnComplete(callback);
			LogAssert.Expect(LogType.Exception, "InvalidOperationException: isolated subscriber");
			tween.Complete();
			Assert.That(called, Is.EqualTo(1));
			LogAssert.Expect(LogType.Exception, "InvalidOperationException: isolated subscriber");
			tween.Rewind().Complete();
			Assert.That(called, Is.EqualTo(12));
		}

		[Test]
		public void PrimitivesRejectInvalidQuaternionAndInterpolateLargeOppositeValues()
		{
			using TweenManager manager = new TweenManager();
			Assert.Throws<ArgumentOutOfRangeException>(() =>
				manager.To(this, () => Quaternion.identity, _ => { }, default(Quaternion), 1f, false));
			float value = -float.MaxValue;
			manager.To(this, () => value, next => value = next, float.MaxValue, 1f, false)
				.SetEase(EaseType.Linear).Goto(0.5f);
			Assert.That(value, Is.Zero);
			Assert.Throws<ArgumentOutOfRangeException>(() => EaseUtility.Evaluate(EaseType.Linear, float.NaN));
			Assert.Throws<ArgumentOutOfRangeException>(() => EaseUtility.Evaluate(EaseType.Linear, float.PositiveInfinity));
		}

		[TestCase(EaseType.InOutBack, 0.5f)]
		[TestCase(EaseType.InOutElastic, 0.5f)]
		[TestCase(EaseType.InOutExpo, 0.5f)]
		[TestCase(EaseType.InOutCirc, 0.5f)]
		[TestCase(EaseType.OutBounce, 1f / 2.75f)]
		[TestCase(EaseType.OutBounce, 2f / 2.75f)]
		[TestCase(EaseType.OutBounce, 2.5f / 2.75f)]
		public void EasingIsContinuousAcrossInternalSegments(EaseType ease, float boundary)
		{
			const float offset = 0.000001f;
			float left = EaseUtility.Evaluate(ease, boundary - offset);
			float right = EaseUtility.Evaluate(ease, boundary + offset);
			Assert.That(left, Is.EqualTo(right).Within(0.003f));
		}
	}
}
#endif
