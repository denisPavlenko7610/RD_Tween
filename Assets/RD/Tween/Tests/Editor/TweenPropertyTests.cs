#if UNITY_INCLUDE_TESTS
using System;
using NUnit.Framework;

namespace RD.Tween.Tests
{
	public sealed class TweenPropertyTests
	{
		private float _value;

		[SetUp]
		public void SetUp()
		{
			_value = 0f;
		}

		private float Getter() => _value;

		private void Setter(float value)
		{
			_value = value;
		}

		[Test]
		public void To_WithoutAutoPlay_StartsIdleAndLeavesValueUntouched()
		{
			PropertyTween<float> tween = Tween.To(
				this,
				Getter,
				Setter,
				endValue: 10f,
				duration: 1f,
				autoPlay: false
			);

			Assert.IsFalse(tween.IsPlaying);
			Assert.IsFalse(tween.IsActive);
			Assert.That(tween.State, Is.EqualTo(TweenState.Idle));
			Assert.That(_value, Is.EqualTo(0f).Within(0.0001f));
		}

		[Test]
		public void To_DefaultEaseIsOutQuad()
		{
			Tween.To(this, Getter, Setter, 10f, 1f, autoPlay: false)
				.GotoNormalized(0.25f);

			Assert.That(_value, Is.EqualTo(4.375f).Within(0.0001f));
		}

		[Test]
		public void To_LinearEase_InterpolatesHalfway()
		{
			Tween.To(this, Getter, Setter, 10f, 1f, autoPlay: false)
				.SetEase(EaseType.Linear)
				.GotoNormalized(0.5f);

			Assert.That(_value, Is.EqualTo(5f).Within(0.0001f));
		}

		[Test]
		public void To_NormalizedPositionOne_ReachesEndValue()
		{
			Tween.To(this, Getter, Setter, 10f, 1f, autoPlay: false)
				.SetEase(EaseType.Linear)
				.GotoNormalized(1f);

			Assert.That(_value, Is.EqualTo(10f).Within(0.0001f));
		}

		[Test]
		public void SetRelative_AddsDeltaOntoCurrentStart()
		{
			_value = 3f;

			Tween.To(this, Getter, Setter, 5f, 1f, autoPlay: false)
				.SetRelative()
				.SetEase(EaseType.Linear)
				.GotoNormalized(1f);

			Assert.That(_value, Is.EqualTo(8f).Within(0.0001f));
		}

		[Test]
		public void From_SeedsStartValueAtFirstEvaluation()
		{
			Tween.To(this, Getter, Setter, 10f, 1f, autoPlay: false)
				.From(5f)
				.SetEase(EaseType.Linear)
				.GotoNormalized(0f);

			Assert.That(_value, Is.EqualTo(5f).Within(0.0001f));
		}

		[TestCase(float.NaN)]
		[TestCase(float.PositiveInfinity)]
		public void To_NonFiniteEndValue_ThrowsArgumentOutOfRange(float endValue)
		{
			Assert.Throws<ArgumentOutOfRangeException>(
				() => _ = Tween.To(this, Getter, Setter, endValue, 1f, autoPlay: false)
			);
		}

		[Test]
		public void To_NegativeDuration_ThrowsArgumentOutOfRange()
		{
			Assert.Throws<ArgumentOutOfRangeException>(
				() => _ = Tween.To(this, Getter, Setter, 10f, -1f, autoPlay: false)
			);
		}

		[TestCase(float.NaN)]
		[TestCase(float.PositiveInfinity)]
		public void To_NonFiniteDuration_ThrowsArgumentOutOfRange(float duration)
		{
			Assert.Throws<ArgumentOutOfRangeException>(
				() => _ = Tween.To(this, Getter, Setter, 10f, duration, autoPlay: false)
			);
		}

		[Test]
		public void To_NullGetterOrSetter_ThrowsArgumentNull()
		{
			Assert.Throws<ArgumentNullException>(
				() => _ = Tween.To(this, null, Setter, 10f, 1f, autoPlay: false)
			);
			Assert.Throws<ArgumentNullException>(
				() => _ = Tween.To(this, Getter, null, 10f, 1f, autoPlay: false)
			);
		}

		[Test]
		public void SetEase_UndefinedEaseType_ThrowsArgumentOutOfRange()
		{
			PropertyTween<float> tween = Tween.To(
				this,
				Getter,
				Setter,
				10f,
				1f,
				autoPlay: false
			);

			Assert.Throws<ArgumentOutOfRangeException>(
				() => _ = tween.SetEase((EaseType)999)
			);
		}
	}
}
#endif
