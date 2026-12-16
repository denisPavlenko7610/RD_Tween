#if UNITY_INCLUDE_TESTS
using System;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace RD.Tween.Tests
{
	public sealed class TweenEffectsRegressionTests
	{
		private GameObject _parent;
		private Transform _transform;

		[SetUp]
		public void SetUp()
		{
			_parent = new GameObject("Effect parent");
			_transform = new GameObject("Effect target").transform;
			_transform.SetParent(_parent.transform, false);
		}

		[TearDown]
		public void TearDown()
		{
			if (_transform != null)
			{
				Tween.Kill(_transform);
			}

			Object.DestroyImmediate(_parent);
		}

		[Test]
		public void LocalJumpUsesParentSpaceAndHitsExactEndpoints()
		{
			Vector3 target = new Vector3(2f, 0f, 0f);
			TweenCore jump = _transform.LocalJumpTo(target, 1f, 2f, autoPlay: false).SetLoops(2, TweenLoopType.Yoyo);
			jump.Goto(0.5f);
			Assert.That(_transform.localPosition, Is.EqualTo(new Vector3(1f, 2f, 0f)));
			_parent.transform.position = Vector3.right * 10f;
			jump.Goto(0.5f);
			Assert.That(_transform.position, Is.EqualTo(new Vector3(11f, 2f, 0f)));
			jump.Complete();
			Assert.That(_transform.localPosition, Is.EqualTo(Vector3.zero));
			jump.Rewind().Goto(1f);
			Assert.That(_transform.localPosition, Is.EqualTo(target));
		}

		[Test]
		public void PunchReplaysFromOriginalValueWithoutAccumulation()
		{
			Vector3 start = _transform.localPosition = Vector3.one;
			TweenCore punch = _transform.PunchLocalPosition(Vector3.one, 1f, vibrato: 2, autoPlay: false);
			punch.Goto(0.125f);
			Vector3 first = _transform.localPosition;
			Assert.That(first, Is.Not.EqualTo(start));
			punch.Kill();
			Assert.That(_transform.localPosition, Is.EqualTo(first));

			_transform.localPosition = start;
			punch = _transform.PunchLocalPosition(Vector3.one, 1f, vibrato: 2, autoPlay: false);
			punch.Goto(0.125f).Complete();
			Assert.That(_transform.localPosition, Is.EqualTo(start));
			punch.Rewind().Goto(0.125f);
			Assert.That(_transform.localPosition, Is.EqualTo(first));
		}

		[Test]
		public void ShakeHasSeededSamplesAndNoInitialJumpOrGlobalRandomWrites()
		{
			Random.State state = Random.state;
			Vector3 start = _transform.localPosition = Vector3.one;
			TweenCore first = _transform.ShakeLocalPosition(Vector3.one, 1f, seed: 567, autoPlay: false);
			first.Goto(0f);
			Assert.That(_transform.localPosition, Is.EqualTo(start));
			first.Goto(0.25f);
			Vector3 offset = _transform.localPosition;
			first.Complete();
			Assert.That(_transform.localPosition, Is.EqualTo(start));

			_transform.ShakeLocalPosition(Vector3.one, 1f, seed: 567, autoPlay: false).Goto(0.25f);
			Assert.That(_transform.localPosition, Is.EqualTo(offset));
			Assert.That(Random.state, Is.EqualTo(state));
		}

		[Test]
		public void ZeroDurationRotationEffectsRestoreOriginalRotationAndInvalidInputsFailAtCreation()
		{
			Quaternion start = _transform.localRotation = Quaternion.Euler(0f, 45f, 0f);
			_transform.ShakeRotation(Vector3.one, 0f, autoPlay: false).Complete();
			_transform.PunchRotation(Vector3.one, 0f, autoPlay: false).Complete();
			Assert.That(Quaternion.Angle(start, _transform.localRotation), Is.LessThan(0.05f));
			Vector3 invalid = Vector3.one * float.PositiveInfinity;
			Assert.Throws<ArgumentOutOfRangeException>(() => _transform.JumpTo(invalid, 1f, 1f));
			Assert.Throws<ArgumentOutOfRangeException>(() => _transform.PunchRotation(invalid, 1f));
			Assert.Throws<ArgumentOutOfRangeException>(() => _transform.RotateTo(invalid, 1f));
			Assert.Throws<ArgumentOutOfRangeException>(() => _transform.ShakePosition(invalid, 1f));
			Assert.Throws<ArgumentOutOfRangeException>(() => _transform.ShakeRotation(Vector3.one, 1f, int.MaxValue));
		}
	}
}
#endif
