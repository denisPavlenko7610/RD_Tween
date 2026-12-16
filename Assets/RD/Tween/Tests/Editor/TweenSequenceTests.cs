#if UNITY_INCLUDE_TESTS
using System;
using NUnit.Framework;

namespace RD.Tween.Tests
{
	public sealed class TweenSequenceTests
	{
		private float _value;

		[TearDown]
		public void TearDown()
		{
			_value = 0f;
		}

		private float Getter() => _value;

		private void Setter(float value)
		{
			_value = value;
		}

		private PropertyTween<float> CreateChild(float endValue, float duration)
		{
			return Tween.To(
				this,
				Getter,
				Setter,
				endValue,
				duration,
				autoPlay: false
			);
		}

		[Test]
		public void NewSequence_IsNotPlaying()
		{
			TweenSequence sequence = Tween.Sequence();

			Assert.IsFalse(sequence.IsPlaying);
			Assert.IsFalse(sequence.IsActive);
		}

		[Test]
		public void Join_BeforeAnyAppend_StartsAtTimelineZero()
		{
			TweenSequence sequence = Tween.Sequence();

			sequence.Join(CreateChild(10f, 0.5f));

			Assert.That(sequence.Duration, Is.EqualTo(0.5f).Within(0.0001f));
		}

		[Test]
		public void Append_Join_ComposesAnOverlappingTimeline()
		{
			TweenSequence sequence = Tween.Sequence();

			sequence
				.Append(CreateChild(10f, 1f))
				.Join(CreateChild(5f, 0.4f));

			Assert.That(sequence.Duration, Is.EqualTo(1f).Within(0.0001f));
		}

		[Test]
		public void AppendInterval_ExtendsTimeline_AndAnchorsNextJoin()
		{
			TweenSequence sequence = Tween.Sequence();

			sequence
				.Append(CreateChild(10f, 1f))
				.AppendInterval(0.5f)
				.Join(CreateChild(5f, 0.3f));

			Assert.That(sequence.Duration, Is.EqualTo(1.5f).Within(0.0001f));
		}

		[Test]
		public void Insert_InsideExistingTimeline_DoesNotShrinkDuration()
		{
			TweenSequence sequence = Tween.Sequence();

			sequence
				.Append(CreateChild(10f, 1f))
				.Insert(0.25f, CreateChild(5f, 1f));

			Assert.That(sequence.Duration, Is.EqualTo(1.25f).Within(0.0001f));
		}

		[Test]
		public void SequenceGoto_EvaluatesChildrenAtTheirLocalTime()
		{
			TweenSequence sequence = Tween.Sequence();
			sequence.Append(
				CreateChild(100f, 1f).SetEase(EaseType.Linear)
			);

			sequence.GotoNormalized(0.5f);

			Assert.That(_value, Is.EqualTo(50f).Within(0.0001f));
		}

		[Test]
		public void Append_NullChild_ThrowsArgumentNull()
		{
			TweenSequence sequence = Tween.Sequence();

			Assert.Throws<ArgumentNullException>(() => _ = sequence.Append(null));
		}

		[Test]
		public void Append_SelfReference_ThrowsInvalidOperation()
		{
			TweenSequence sequence = Tween.Sequence();

			Assert.Throws<InvalidOperationException>(() => _ = sequence.Append(sequence));
		}

		[Test]
		public void Append_ChildWithMultipleLoops_ThrowsInvalidOperation()
		{
			TweenSequence sequence = Tween.Sequence();
			PropertyTween<float> child = (PropertyTween<float>)CreateChild(10f, 1f).SetLoops(2);

			Assert.Throws<InvalidOperationException>(() => _ = sequence.Append(child));
		}

		[Test]
		public void Append_ChildWithCallbacks_ThrowsInvalidOperation()
		{
			TweenSequence sequence = Tween.Sequence();
			PropertyTween<float> child = (PropertyTween<float>)CreateChild(10f, 1f)
				.OnComplete(() => { });

			Assert.Throws<InvalidOperationException>(() => _ = sequence.Append(child));
		}

		[Test]
		public void Append_AlreadyStartedChild_ThrowsInvalidOperation()
		{
			TweenSequence sequence = Tween.Sequence();
			PropertyTween<float> child = CreateChild(10f, 1f);
			child.Goto(0.1f);

			Assert.Throws<InvalidOperationException>(() => _ = sequence.Append(child));
		}

		[Test]
		public void Append_SameChildTwice_ThrowsInvalidOperation()
		{
			TweenSequence sequence = Tween.Sequence();
			PropertyTween<float> child = CreateChild(10f, 1f);
			sequence.Append(child);

			Assert.Throws<InvalidOperationException>(() => _ = sequence.Append(child));
		}

		[TestCase(-0.1f)]
		[TestCase(float.NaN)]
		[TestCase(float.PositiveInfinity)]
		public void AppendInterval_InvalidDuration_ThrowsArgumentOutOfRange(float duration)
		{
			TweenSequence sequence = Tween.Sequence();

			Assert.Throws<ArgumentOutOfRangeException>(
				() => _ = sequence.AppendInterval(duration)
			);
		}

		[TestCase(-0.1f)]
		[TestCase(float.NaN)]
		[TestCase(float.PositiveInfinity)]
		public void Insert_InvalidTime_ThrowsArgumentOutOfRange(float time)
		{
			TweenSequence sequence = Tween.Sequence();

			Assert.Throws<ArgumentOutOfRangeException>(
				() => _ = sequence.Insert(time, CreateChild(10f, 1f))
			);
		}

		[Test]
		public void Editing_AfterSequenceStarted_ThrowsInvalidOperation()
		{
			TweenSequence sequence = Tween.Sequence();
			sequence.Append(CreateChild(10f, 1f));

			sequence.Goto(0.5f);

			Assert.Throws<InvalidOperationException>(
				() => _ = sequence.Append(CreateChild(20f, 1f))
			);
		}

		[Test]
		public void SequenceOwnedChild_RejectsDirectControl()
		{
			TweenSequence sequence = Tween.Sequence();
			PropertyTween<float> child = CreateChild(10f, 1f);
			sequence.Append(child);

			Assert.Throws<InvalidOperationException>(() => _ = child.Kill());
		}
	}
}
#endif
