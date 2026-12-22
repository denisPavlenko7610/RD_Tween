#if UNITY_INCLUDE_TESTS
using System;
using NUnit.Framework;

namespace RDTween.Tests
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
				duration: 1f
			);

			Assert.IsFalse(tween.IsPlaying);
			Assert.IsFalse(tween.IsActive);
			Assert.That(tween.State, Is.EqualTo(TweenState.Idle));
			Assert.That(_value, Is.EqualTo(0f).Within(0.0001f));
		}

		[Test]
		public void To_DefaultEaseIsOutQuad()
		{
			Tween.To(this, Getter, Setter, 10f, 1f)
				.Goto(0.25f);

			Assert.That(_value, Is.EqualTo(4.375f).Within(0.0001f));
		}

		[Test]
		public void To_LinearEase_InterpolatesHalfway()
		{
			Tween.To(this, Getter, Setter, 10f, 1f)
				.SetEase(EaseType.Linear)
				.Goto(0.5f);

			Assert.That(_value, Is.EqualTo(5f).Within(0.0001f));
		}

		[Test]
		public void To_NormalizedPositionOne_ReachesEndValue()
		{
			Tween.To(this, Getter, Setter, 10f, 1f)
				.SetEase(EaseType.Linear)
				.Goto(1f);

			Assert.That(_value, Is.EqualTo(10f).Within(0.0001f));
		}

		[Test]
		public void SetRelative_AddsDeltaOntoCurrentStart()
		{
			_value = 3f;

			Tween.To(this, Getter, Setter, 5f, 1f)
				.SetRelative()
				.SetEase(EaseType.Linear)
				.Goto(1f);

			Assert.That(_value, Is.EqualTo(8f).Within(0.0001f));
		}

		[Test]
		public void From_SeedsStartValueAtFirstEvaluation()
		{
			Tween.To(this, Getter, Setter, 10f, 1f)
				.From(5f)
				.SetEase(EaseType.Linear)
				.Goto(0f);

			Assert.That(_value, Is.EqualTo(5f).Within(0.0001f));
		}

		[TestCase(float.NaN)]
		[TestCase(float.PositiveInfinity)]
		public void To_NonFiniteEndValue_ThrowsArgumentOutOfRange(float endValue)
		{
			Assert.Throws<ArgumentOutOfRangeException>(
				() => _ = Tween.To(this, Getter, Setter, endValue, 1f)
			);
		}

		[Test]
		public void To_NegativeDuration_ThrowsArgumentOutOfRange()
		{
			Assert.Throws<ArgumentOutOfRangeException>(
				() => _ = Tween.To(this, Getter, Setter, 10f, -1f)
			);
		}

		[TestCase(float.NaN)]
		[TestCase(float.PositiveInfinity)]
		public void To_NonFiniteDuration_ThrowsArgumentOutOfRange(float duration)
		{
			Assert.Throws<ArgumentOutOfRangeException>(
				() => _ = Tween.To(this, Getter, Setter, 10f, duration)
			);
		}

		[Test]
		public void To_NullGetterOrSetter_ThrowsArgumentNull()
		{
			Assert.Throws<ArgumentNullException>(
				() => _ = Tween.To(this, null, Setter, 10f, 1f)
			);
			Assert.Throws<ArgumentNullException>(
				() => _ = Tween.To(this, Getter, null, 10f, 1f)
			);
		}

		[Test]
		public void FluentChain_KeepsConcreteTypeAfterBaseSetters()
		{
			bool completed = false;

			// Compiles only if SetDelay/SetLoops/OnComplete/Pause keep returning PropertyTween<float>.
			PropertyTween<float> tween = Tween.To(this, Getter, Setter, 10f, 1f)
				.SetDelay(0.5f)
				.SetLoops(2, TweenLoopType.Yoyo)
				.OnComplete(() => completed = true)
				.SetEase(EaseType.Linear)
				.SetRelative()
				.Pause();

			Assert.That(tween.Delay, Is.EqualTo(0.5f));
			Assert.That(tween.Loops, Is.EqualTo(2));
			Assert.IsFalse(completed);
		}

		[Test]
		public void SetEase_UndefinedEaseType_ThrowsArgumentOutOfRange()
		{
			PropertyTween<float> tween = Tween.To(
				this,
				Getter,
				Setter,
				10f,
				1f
			);

			Assert.Throws<ArgumentOutOfRangeException>(
				() => _ = tween.SetEase((EaseType)999)
			);
		}
	}
}
#endif

#if UNITY_INCLUDE_TESTS
// Consumer code living under RD.* must be able to write Tween.To without a namespace collision.
namespace RD.Consumer.Tests
{
	using NUnit.Framework;
	using RDTween;

	public sealed class NamespaceUsageTests
	{
		[Test]
		public void TweenFacadeResolvesInsideRdNamespace()
		{
			float value = 0f;

			Tween.To(this, () => value, next => value = next, 1f, 1f).Goto(1f);

			Assert.That(value, Is.EqualTo(1f));
		}
	}
}
#endif
