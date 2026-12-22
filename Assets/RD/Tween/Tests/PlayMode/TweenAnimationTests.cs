#if UNITY_INCLUDE_TESTS
using NUnit.Framework;
using UnityEngine;

namespace RDTween.Tests
{
	public sealed class TweenAnimationTests
	{
		private GameObject _object;

		[SetUp]
		public void SetUp()
		{
			// Inactive, so the component can be configured before OnEnable plays it.
			_object = new GameObject("animation");
			_object.SetActive(false);
		}

		[TearDown]
		public void TearDown()
		{
			Object.DestroyImmediate(_object);
			Tween.KillAll();
		}

		private TweenAnimation Add(TweenAnimationKind kind)
		{
			TweenAnimation animation = _object.AddComponent<TweenAnimation>();
			animation.kind = kind;
			animation.ease = EaseType.Linear;
			animation.duration = 1f;
			return animation;
		}

		[Test]
		public void PlaysOnEnableAndRaisesOnComplete()
		{
			int completed = 0;
			TweenAnimation animation = Add(TweenAnimationKind.LocalMove);
			animation.vector = new Vector3(2f, 0f, 0f);
			animation.onComplete.AddListener(() => completed++);

			_object.SetActive(true);
			animation.Tween.Complete();

			Assert.That(_object.transform.localPosition.x, Is.EqualTo(2f).Within(0.001f));
			Assert.That(completed, Is.EqualTo(1));
		}

		[Test]
		public void RelativeFromDoesNotDriftAcrossReplays()
		{
			TweenAnimation animation = Add(TweenAnimationKind.LocalMove);
			animation.vector = new Vector3(0f, -3f, 0f);
			animation.relative = true;
			animation.from = true;

			_object.SetActive(true);
			Assert.That(_object.transform.localPosition.y, Is.EqualTo(-3f).Within(0.001f));
			animation.Tween.Goto(0.5f);
			_object.SetActive(false);
			_object.SetActive(true);
			Assert.That(_object.transform.localPosition.y, Is.EqualTo(-3f).Within(0.001f));
			animation.Tween.Complete();
			Assert.That(_object.transform.localPosition.y, Is.Zero.Within(0.001f));
		}

		[Test]
		public void RelativePathStartsAtTheObjectAndReplaysWithoutDrift()
		{
			_object.transform.localPosition = new Vector3(5f, 0f, 0f);
			TweenAnimation animation = Add(TweenAnimationKind.Path);
			animation.waypoints = new[] { new Vector3(1f, 0f, 0f), new Vector3(1f, 2f, 0f) };
			animation.relative = true;

			_object.SetActive(true);
			animation.Tween.Complete();
			Assert.That(_object.transform.localPosition, Is.EqualTo(new Vector3(6f, 2f, 0f)));
			animation.Restart();
			animation.Tween.Complete();

			Assert.That(_object.transform.localPosition, Is.EqualTo(new Vector3(6f, 2f, 0f)));
		}

		[Test]
		public void FadeUsesTheCanvasGroupAndDisablePauses()
		{
			CanvasGroup group = _object.AddComponent<CanvasGroup>();
			TweenAnimation animation = Add(TweenAnimationKind.Fade);
			animation.alpha = 0f;
			animation.playOnEnable = false;

			_object.SetActive(true);
			Assert.That(animation.Tween, Is.Null);
			animation.Play();
			_object.SetActive(false);
			Assert.IsTrue(animation.Tween.IsPaused);
			_object.SetActive(true);
			Assert.IsTrue(animation.Tween.IsPlaying);
			animation.Tween.Complete();

			Assert.That(group.alpha, Is.Zero);
		}
	}
}
#endif
