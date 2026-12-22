#if UNITY_INCLUDE_TESTS
using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

namespace RDTween.Tests
{
	public sealed class TweenBlockThreeTests
	{
		private float _value;
		private GameObject _object;

		[SetUp]
		public void SetUp()
		{
			_value = 0f;
			_object = new GameObject("block three");
		}

		[TearDown]
		public void TearDown()
		{
			Tween.KillAll();
			UnityEngine.Object.DestroyImmediate(_object);
		}

		private PropertyTween<float> To(float end, float duration = 1f) =>
			Tween.To(this, () => _value, v => _value = v, end, duration).SetEase(EaseType.Linear);

		[Test]
		public void PlayBackwardsReturnsFromTheEndAndPausesAtTheStart()
		{
			int rewound = 0;
			int resumed = 0;
			PropertyTween<float> tween = To(10f).OnRewound(() => rewound++);
			tween.Tick(2f);
			Assert.IsTrue(tween.IsComplete);

			tween.PlayBackwards();
			Await(tween, () => resumed++);
			tween.Tick(0.25f);
			Assert.That(_value, Is.EqualTo(7.5f).Within(0.001f));

			tween.Pause();
			tween.Resume();
			Assert.IsTrue(tween.IsBackwards);
			tween.Tick(5f);

			Assert.That(_value, Is.Zero);
			Assert.IsTrue(tween.IsPaused);
			Assert.That(rewound, Is.EqualTo(1));
			Assert.That(resumed, Is.EqualTo(1));

			tween.Play();
			tween.Tick(0.5f);
			Assert.That(_value, Is.EqualTo(5f).Within(0.001f));
		}

		[Test]
		public void SequenceCallbacksAreQuietBackwardsAndRunAgainForward()
		{
			int calls = 0;
			TweenSequence sequence = Tween.Sequence()
				.Append(To(10f))
				.InsertCallback(0.5f, () => calls++);

			sequence.Tick(2f);
			sequence.PlayBackwards();
			sequence.Tick(2f);
			Assert.That(calls, Is.EqualTo(1));
			Assert.That(_value, Is.Zero);

			sequence.Play();
			sequence.Tick(0.75f);
			Assert.That(calls, Is.EqualTo(2));
		}

		[Test]
		public void SpeedBasedDurationComesFromTheDistance()
		{
			Transform transform = _object.transform;

			PropertyTween<Vector3> move = transform.MoveTo(new Vector3(10f, 0f, 0f), 5f).SetSpeedBased();
			Assert.That(move.Duration, Is.EqualTo(2f).Within(0.001f));

			PropertyTween<float> relative = To(3f, 6f).SetSpeedBased().SetRelative().From(1f);
			Assert.That(relative.Duration, Is.EqualTo(0.5f).Within(0.001f));
		}

		[Test]
		public void PathVisitsWaypointsAtAnEvenPace()
		{
			Transform transform = _object.transform;
			Vector3[] points = { new Vector3(1f, 0f, 0f), new Vector3(1f, 3f, 0f) };

			PropertyTween<float> path = transform.PathTo(points, 1f, smooth: false).SetEase(EaseType.Linear);
			path.Goto(0.25f);
			Assert.That(Vector3.Distance(transform.position, points[0]), Is.LessThan(0.01f));
			path.Goto(0.625f);
			Assert.That(Vector3.Distance(transform.position, new Vector3(1f, 1.5f, 0f)), Is.LessThan(0.01f));
			path.Complete();
			Assert.That(transform.position, Is.EqualTo(points[1]));

			transform.position = Vector3.zero;
			PropertyTween<float> curve = transform.PathTo(points, 2f).SetSpeedBased();
			Assert.That(curve.Duration, Is.GreaterThan(1.9f));
			curve.Complete();
			Assert.That(transform.position, Is.EqualTo(points[1]));
		}

		[Test]
		public void VisualElementExtensionsWriteStyles()
		{
			VisualElement element = new VisualElement();
			element.style.opacity = 1f;

			element.FadeTo(0f, 1f).SetEase(EaseType.Linear).Goto(0.5f);
			element.TranslateTo(new Vector2(10f, 20f), 1f).Complete();
			element.ScaleTo(2f, 1f).Complete();
			element.RotateTo(720f, 1f).Complete();
			element.BackgroundColorTo(Color.red, 1f).Complete();

			Assert.That(element.style.opacity.value, Is.EqualTo(0.5f).Within(0.001f));
			Assert.That(element.style.translate.value.y.value, Is.EqualTo(20f));
			Assert.That(element.style.scale.value.value.x, Is.EqualTo(2f));
			Assert.That(element.style.rotate.value.angle.ToDegrees(), Is.EqualTo(720f).Within(0.01f));
			Assert.That(element.style.backgroundColor.value, Is.EqualTo(Color.red));
		}

		private static async void Await(TweenCore tween, Action finished)
		{
			await tween;
			finished();
		}
	}
}
#endif
