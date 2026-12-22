#if UNITY_INCLUDE_TESTS
using System;
using NUnit.Framework;

namespace RDTween.Tests
{
	// Continuations run synchronously, so no frames are needed.
	public sealed class TweenAwaitTests
	{
		private float _value;
		private int _resumed;

		[SetUp]
		public void SetUp() => _resumed = 0;

		[TearDown]
		public void TearDown() => Tween.KillAll();

		private PropertyTween<float> Create() => Tween.To(this, () => _value, v => _value = v, 1f, 1f);

		private async void Await(TweenCore tween)
		{
			await tween;
			_resumed++;
		}

		[Test]
		public void AwaitResumesOnCompleteAndKill()
		{
			TweenCore completed = Create();
			TweenCore killed = Create();
			Await(completed);
			Await(completed);
			Await(killed);
			Assert.That(_resumed, Is.Zero);

			completed.Complete(withCallbacks: false);
			Assert.That(_resumed, Is.EqualTo(2));

			killed.Kill();
			Assert.That(_resumed, Is.EqualTo(3));

			Await(killed);
			Assert.That(_resumed, Is.EqualTo(4));
		}

		[Test]
		public void RestartInsideOnCompleteStillResumesTheWaiter()
		{
			TweenCore tween = Create();
			tween.OnComplete(() => tween.Restart());
			Await(tween);

			tween.Complete();

			Assert.That(_resumed, Is.EqualTo(1));
			Assert.IsTrue(tween.IsPlaying);
		}

		[Test]
		public void AwaitedTweenCannotBecomeASequenceChild()
		{
			TweenCore tween = Create();
			Await(tween);

			Assert.Throws<InvalidOperationException>(() => Tween.Sequence().Append(tween));
		}
	}
}
#endif
