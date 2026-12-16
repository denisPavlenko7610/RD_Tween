#if UNITY_INCLUDE_TESTS
using System;
using NUnit.Framework;
using UnityEngine;

namespace RD.Tween.Tests
{
	public sealed class TweenTimelineRegressionTests
	{
		private TweenManager _manager;
		private float _value;
		private float _other;

		[SetUp]
		public void SetUp()
		{
			_manager = new TweenManager();
			_value = 0f;
			_other = 2f;
		}

		[TearDown]
		public void TearDown() => _manager.Dispose();

		[Test]
		public void DirectEndSeekAndBackwardSeekUseChronologicalCapture()
		{
			TweenSequence sequence = _manager.Sequence()
				.Insert(1f, Child(20f))
				.Insert(0f, Child(10f));

			sequence.Goto(2f);
			Assert.That(_value, Is.EqualTo(20f));
			sequence.Goto(1f);
			Assert.That(_value, Is.EqualTo(10f));
			sequence.Goto(0.5f);
			Assert.That(_value, Is.EqualTo(5f));
			sequence.Rewind();
			Assert.That(_value, Is.Zero);
			sequence.GotoNormalized(0.75f);
			Assert.That(_value, Is.EqualTo(15f));
		}

		[Test]
		public void NestedDelayedZeroDurationRestoresIndependentPropertyBeforeActivation()
		{
			TweenCore step = _manager.To(this, () => _other, value => _other = value, 42f, 0f, false)
				.From(8f)
				.SetDelay(0.25f);
			TweenSequence inner = _manager.Sequence().Append(step).Append(Child(20f));
			inner.SetDelay(0.25f);
			TweenSequence outer = _manager.Sequence().Append(Child(10f)).Append(inner);

			outer.Goto(1.5f);
			Assert.That(_other, Is.EqualTo(42f));
			Assert.That(_value, Is.EqualTo(10f));
			outer.Goto(1.49f);
			Assert.That(_other, Is.EqualTo(2f));
			outer.Complete();
			Assert.That(step.IsComplete, Is.True);
			Assert.That(_value, Is.EqualTo(20f));
			outer.Kill();
			Assert.That(inner.IsKilled && step.IsKilled, Is.True);
		}

		[Test]
		public void OverlapIsSampledAtActivationAndLaterWriterKeepsPrecedence()
		{
			TweenSequence sequence = _manager.Sequence().Append(Child(20f, 2f)).Insert(0.5f, Child(50f, 0.5f));
			sequence.Goto(0.75f);
			Assert.That(_value, Is.EqualTo(27.5f));
			sequence.Goto(2f);
			Assert.That(_value, Is.EqualTo(50f));
			sequence.Goto(0.25f);
			Assert.That(_value, Is.EqualTo(2.5f));
		}

		[Test]
		public void OwnershipRejectionsLeaveBothSidesUnchanged()
		{
			using TweenManager otherManager = new TweenManager();
			TweenSequence outer = _manager.Sequence();
			TweenSequence inner = _manager.Sequence().Append(Child(10f));
			TweenSequence foreign = otherManager.Sequence();
			Assert.Throws<InvalidOperationException>(() => outer.Insert(2f, foreign));
			Assert.That(foreign.State, Is.EqualTo(TweenState.Idle));
			Assert.That(outer.Duration, Is.Zero);
			outer.Append(inner);
			Assert.Throws<InvalidOperationException>(() => inner.Append(outer));
			Assert.Throws<InvalidOperationException>(() => inner.SetDelay(2f));
			Assert.Throws<InvalidOperationException>(() => inner.SetSpeed(2f));
			Assert.Throws<InvalidOperationException>(() => inner.SetUpdate(true));
			Assert.Throws<InvalidOperationException>(() => inner.SetTarget(this));
			Assert.Throws<InvalidOperationException>(() => inner.SetId("child"));
			Assert.That(outer.Duration, Is.EqualTo(1f));
		}

		[Test]
		public void IntervalOverflowLeavesDurationAndJoinAnchorUntouched()
		{
			TweenSequence sequence = _manager.Sequence().AppendInterval(float.MaxValue);
			Assert.Throws<InvalidOperationException>(() => sequence.AppendInterval(float.MaxValue));
			sequence.Join(Child(10f));
			Assert.That(sequence.Duration, Is.EqualTo(float.MaxValue));
		}

		[Test]
		public void SeekingAtFirstYoyoBoundaryAndCompletingSecondCycleAgreeWithPublicProgress()
		{
			TweenCore tween = Child(10f).SetLoops(2, TweenLoopType.Yoyo).SetDelay(2f);
			tween.GotoNormalized(1f);
			Assert.That(tween.Elapsed, Is.EqualTo(3d));
			Assert.That(tween.LoopsDone, Is.EqualTo(1));
			Assert.That(tween.NormalizedPosition, Is.EqualTo(1f));
			Assert.That(_value, Is.EqualTo(10f));
			tween.Complete();
			Assert.That(tween.Elapsed, Is.EqualTo(4d));
			Assert.That(tween.LoopsDone, Is.EqualTo(2));
			Assert.That(tween.NormalizedPosition, Is.Zero);
			Assert.That(_value, Is.Zero);
		}

		[Test]
		public void TimingDoesNotRoundTinyDurationsToCycleBoundaryOrOverflowLong()
		{
			const float duration = 1e-10f;
			double quarter = duration * 0.25d;
			Assert.That(TweenTiming.LoopsDone(quarter, duration, -1), Is.Zero);
			Assert.That(TweenTiming.Position(quarter, duration, -1, TweenLoopType.Restart), Is.EqualTo(0.25d));
			Assert.That(TweenTiming.Position(duration * 2d, duration, -1, TweenLoopType.Restart), Is.EqualTo(1d));
			Assert.That(TweenTiming.Position(duration * 3d, duration, -1, TweenLoopType.Yoyo), Is.EqualTo(1d));
			Assert.That(TweenTiming.Position(duration * 4d, duration, -1, TweenLoopType.Yoyo), Is.Zero);
			Assert.That(TweenTiming.LoopsDone(double.MaxValue, duration, -1), Is.EqualTo(int.MaxValue));
			Assert.That(TweenTiming.Position(double.MaxValue, duration, -1, TweenLoopType.Yoyo), Is.InRange(0d, 1d));
		}

		[Test]
		public void ZeroDurationInfiniteTweenHasOneEffectiveCycle()
		{
			TweenCore tween = Child(7f, 0f).SetLoops(-1);
			Assert.That(tween.TotalDuration, Is.Zero);
			tween.Complete();
			Assert.That(tween.LoopsDone, Is.EqualTo(1));
			Assert.That(_value, Is.EqualTo(7f));
		}

		private PropertyTween<float> Child(float end, float duration = 1f) =>
			_manager.To(this, () => _value, value => _value = value, end, duration, false).SetEase(EaseType.Linear);
	}
}
#endif
