#if UNITY_INCLUDE_TESTS
using System;
using NUnit.Framework;

namespace RDTween.Tests
{
	public sealed class TweenPlayModeTests
	{
		private static readonly object FirstTarget = new object();

		private float _firstValue;

		private float _secondValue;

		private TweenManager _ownedManager;

		[TearDown]
		public void TearDown()
		{
			Tween.KillAll();
			_firstValue = 0f;
			_secondValue = 0f;

			if (_ownedManager != null)
			{
				_ownedManager.Dispose();
				_ownedManager = null;
			}
		}

		[Test]
		public void Sequence_UsesExplicitlyUnplayedChildren()
		{
			PropertyTween<float> first = Tween.To(this, GetFirstValue, SetFirstValue, 10f, 1f);
			PropertyTween<float> second = Tween.To(this, GetSecondValue, SetSecondValue, 20f, 1f);

			TweenSequence sequence = Tween.Sequence()
				.Append(first)
				.Join(second);

			sequence.SetTarget(this).Play();
			sequence.Goto(sequence.Duration * 0.5f);

			Assert.That(_firstValue, Is.EqualTo(7.5f).Within(0.0001f));
			Assert.That(_secondValue, Is.EqualTo(15f).Within(0.0001f));
			Assert.Throws<InvalidOperationException>(() => first.Pause());
			Assert.That(Tween.ActiveCount(), Is.EqualTo(1));
		}

		[Test]
		public void Sequence_RejectsAdvancedChildWithoutTakingOwnership()
		{
			PropertyTween<float> child = Tween.To(this, GetFirstValue, SetFirstValue, 10f, 1f)
				.Goto(0.5f, play: true);
			TweenSequence sequence = Tween.Sequence();
			Assert.Throws<InvalidOperationException>(() => sequence.Append(child));
			Assert.IsTrue(child.IsPlaying);
			Assert.That(sequence.Duration, Is.Zero);
		}

		[Test]
		public void GroupControl_OperatesByTarget()
		{
			TweenCore first = Tween.To(this, GetFirstValue, SetFirstValue, 10f, 1f)
				.SetTarget(FirstTarget);
			TweenCore second = Tween.To(this, GetSecondValue, SetSecondValue, 20f, 1f);

			Assert.That(Tween.Pause(FirstTarget), Is.EqualTo(1));
			Assert.IsTrue(first.IsPaused);
			Assert.IsTrue(second.IsPlaying);

			Assert.That(Tween.Resume(FirstTarget), Is.EqualTo(1));
			Assert.IsTrue(first.IsPlaying);

			Assert.That(Tween.Complete(FirstTarget), Is.EqualTo(1));
			Assert.That(Tween.Complete(this), Is.EqualTo(1));
			Assert.IsTrue(first.IsComplete);
			Assert.IsTrue(second.IsComplete);
			Assert.That(_firstValue, Is.EqualTo(10f).Within(0.0001f));
			Assert.That(_secondValue, Is.EqualTo(20f).Within(0.0001f));
		}

		[Test]
		public void IndependentManagers_IsolateTweensAndDisposeKillsTheirTweens()
		{
			_ownedManager = new TweenManager();
			TweenManager secondManager = new TweenManager();

			try
			{
				TweenCore ownedTween = _ownedManager.To(this, GetFirstValue, SetFirstValue, 10f, 1f);
				TweenCore defaultTween = Tween.To(this, GetSecondValue, SetSecondValue, 20f, 1f);

				Assert.That(ownedTween.IsPlaying, Is.True);
				Assert.That(secondManager.IsTweening(this), Is.False);
				Assert.That(secondManager.KillAll(), Is.EqualTo(0));
				Assert.That(_ownedManager.IsTweening(this), Is.True);
				Assert.That(Tween.IsTweening(this), Is.True);
				Assert.That(Tween.ActiveCount(), Is.EqualTo(1));
				Assert.That(_ownedManager.ActiveCount(), Is.EqualTo(1));

				_ownedManager.Dispose();

				Assert.That(ownedTween.IsKilled, Is.True);
				Assert.That(_ownedManager.ActiveCount(), Is.EqualTo(0));
				Assert.That(defaultTween.IsKilled, Is.False);
				Assert.That(Tween.Kill(this), Is.EqualTo(1));
			}
			finally
			{
				secondManager.Dispose();
			}
		}

		private float GetFirstValue() => _firstValue;

		private float GetSecondValue() => _secondValue;

		private void SetFirstValue(float value)
		{
			_firstValue = value;
		}

		private void SetSecondValue(float value)
		{
			_secondValue = value;
		}
	}
}
#endif