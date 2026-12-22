#if UNITY_INCLUDE_TESTS
using NUnit.Framework;
using RDTween.Editor;
using UnityEngine;

namespace RDTween.Tests
{
	public sealed class TweenPreviewTests
	{
		private GameObject _object;
		private TweenAnimation _animation;

		[SetUp]
		public void SetUp()
		{
			_object = new GameObject("preview");
			_animation = _object.AddComponent<TweenAnimation>();
			_animation.kind = TweenAnimationKind.LocalMove;
			_animation.vector = new Vector3(10f, 0f, 0f);
			_animation.ease = EaseType.Linear;
			_animation.duration = 1f;
		}

		[TearDown]
		public void TearDown()
		{
			TweenPreview.Stop();
			Object.DestroyImmediate(_object);
		}

		[Test]
		public void PreviewPlaysDelayAndLoopsThenRestoresTheObject()
		{
			_animation.delay = 0.5f;
			_animation.loops = 2;
			_animation.loopType = TweenLoopType.Yoyo;

			TweenPreview.Add(_animation);
			TweenPreview.Advance(1f);
			Assert.That(_object.transform.localPosition.x, Is.EqualTo(5f).Within(0.001f));
			TweenPreview.Advance(1f);
			Assert.That(_object.transform.localPosition.x, Is.EqualTo(5f).Within(0.001f));
			TweenPreview.Advance(1f);

			Assert.IsFalse(TweenPreview.IsRunning);
			Assert.That(_object.transform.localPosition, Is.EqualTo(Vector3.zero));
		}

		[Test]
		public void PathPreviewMovesAlongThePointsAndRestores()
		{
			_animation.kind = TweenAnimationKind.Path;
			_animation.smooth = false;
			_animation.waypoints = new[] { new Vector3(4f, 0f, 0f) };

			TweenPreview.Add(_animation);
			TweenPreview.Advance(0.5f);
			Assert.That(_object.transform.localPosition.x, Is.EqualTo(2f).Within(0.01f));
			TweenPreview.Stop();

			Assert.That(_object.transform.localPosition, Is.EqualTo(Vector3.zero));
		}

		[Test]
		public void StopRestoresAFromAnimation()
		{
			_animation.from = true;

			TweenPreview.Add(_animation);
			Assert.That(_object.transform.localPosition.x, Is.EqualTo(10f).Within(0.001f));
			TweenPreview.Stop();

			Assert.That(_object.transform.localPosition, Is.EqualTo(Vector3.zero));
			Assert.That(_animation.Tween, Is.Null);
		}
	}
}
#endif
