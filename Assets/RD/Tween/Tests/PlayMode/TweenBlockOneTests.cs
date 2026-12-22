#if UNITY_INCLUDE_TESTS
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace RDTween.Tests
{
	public sealed class TweenBlockOneTests
	{
		private float _value;
		private readonly List<string> _log = new();
		private GameObject _object;

		[SetUp]
		public void SetUp()
		{
			_value = 0f;
			_log.Clear();
			_object = new GameObject("block one");
		}

		[TearDown]
		public void TearDown()
		{
			Tween.KillAll();
			UnityEngine.Object.DestroyImmediate(_object);
		}

		private PropertyTween<float> To(float end, float duration = 1f) =>
			Tween.To(this, () => _value, v => _value = v, end, duration).SetEase(EaseType.Linear);

		private void Log(string name) => _log.Add($"{name}:{_value:0.##}");

		[Test]
		public void CallbacksRunInTimelineOrderBeforeTheNextTweenStarts()
		{
			TweenSequence sequence = Tween.Sequence()
				.AppendCallback(() => Log("start"))
				.Append(To(10f))
				.AppendCallback(() =>
				{
					Log("middle");
					_value = 100f;
				})
				.Append(To(200f))
				.AppendCallback(() => Log("end"))
				.OnComplete(() => Log("complete"));

			sequence.Tick(1.5f);
			Assert.That(_value, Is.EqualTo(150f).Within(0.001f));
			sequence.Tick(5f);

			Assert.That(_log, Is.EqualTo(new[] { "start:0", "middle:10", "end:200", "complete:200" }));
		}

		[Test]
		public void CallbacksRepeatEveryLoopAndStayQuietOnGoto()
		{
			int calls = 0;
			TweenSequence sequence = Tween.Sequence()
				.Append(To(1f))
				.InsertCallback(0.5f, () => calls++)
				.SetLoops(2, TweenLoopType.Yoyo);

			sequence.Goto(1f);
			Assert.That(calls, Is.Zero);

			sequence.Rewind();
			sequence.Play();
			sequence.Tick(0.6f);
			Assert.That(calls, Is.EqualTo(1));
			sequence.Tick(1.4f);
			Assert.That(calls, Is.EqualTo(2));
		}

		[Test]
		public void CallbackCanKillItsSequence()
		{
			TweenSequence sequence = Tween.Sequence().AppendInterval(1f);
			sequence.AppendCallback(() => sequence.Kill()).Append(To(10f));

			sequence.Tick(1.5f);

			Assert.IsTrue(sequence.IsKilled);
			Assert.That(_value, Is.Zero);
		}

		[Test]
		public void IncrementalContinuesFromThePreviousCycle()
		{
			int loops = 0;
			PropertyTween<float> tween = To(10f)
				.SetLoops(3, TweenLoopType.Incremental)
				.OnLoop(() => loops++);

			tween.Tick(1.5f);
			Assert.That(_value, Is.EqualTo(15f).Within(0.001f));
			Assert.That(loops, Is.EqualTo(1));

			tween.Complete();
			Assert.That(_value, Is.EqualTo(30f).Within(0.001f));
			Assert.That(loops, Is.EqualTo(3));

			tween.Rewind();
			Assert.That(_value, Is.Zero);
		}

		[Test]
		public void IncrementalIsRejectedForSequences()
		{
			Assert.Throws<InvalidOperationException>(() => Tween.Sequence().SetLoops(2, TweenLoopType.Incremental));
		}

		[Test]
		public void CustomEaseAndCurveShapeTheValue()
		{
			To(10f).SetEase(t => t * t).Goto(0.5f);
			Assert.That(_value, Is.EqualTo(2.5f).Within(0.001f));

			_value = 0f;
			To(10f).SetEase(AnimationCurve.Constant(0f, 1f, 0.3f)).Goto(0.5f);
			Assert.That(_value, Is.EqualTo(3f).Within(0.001f));
		}

		[Test]
		public void IntTweenRounds()
		{
			int count = 0;
			Tween.To(this, () => count, v => count = v, 10, 1f).SetEase(EaseType.Linear).Goto(0.26f);

			Assert.That(count, Is.EqualTo(3));
		}

		[Test]
		public void AxisTweenLeavesTheOtherAxesAlone()
		{
			Transform transform = _object.transform;
			transform.position = new Vector3(1f, 2f, 3f);

			transform.MoveYTo(10f, 1f).Complete();

			Assert.That(transform.position, Is.EqualTo(new Vector3(1f, 10f, 3f)));
		}

		[Test]
		public void RotateByKeepsFullTurnsAndFollowsTheTransformLifetime()
		{
			Transform transform = _object.transform;
			PropertyTween<Vector3> tween = transform.LocalRotateBy(new Vector3(0f, 720f, 0f), 1f)
				.SetEase(EaseType.Linear);

			tween.Goto(0.125f);
			Assert.That(Quaternion.Angle(transform.localRotation, Quaternion.Euler(0f, 90f, 0f)), Is.LessThan(0.1f));
			Assert.That(Tween.IsTweening(transform), Is.True);
		}
	}
}
#endif
