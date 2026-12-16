#if UNITY_INCLUDE_TESTS
using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace RD.Tween.Tests
{
	public sealed class TweenSessionRegressionTests
	{
		[UnityTest]
		public IEnumerator DefaultRunnerCannotBeRecreatedDuringShutdownAndNextSessionGetsFreshManager()
		{
			yield return new EnterPlayMode();

			TweenManager first = TweenManager.Default;
			TweenCore active = Tween.To(null, () => 0f, _ => { }, 1f, 100f);
			bool shutdownRejected = false;
			active.OnKill(() =>
				{
					try
					{
						Tween.To(null, () => 0f, _ => { }, 1f, 1f);
					}
					catch (InvalidOperationException)
					{
						shutdownRejected = true;
					}
				}
			);
			yield return new ExitPlayMode();

			Assert.That(first.IsDisposed && active.IsKilled && shutdownRejected, Is.True);
			TweenManager editMode = TweenManager.Default;
			Assert.That(Tween.Sequence().State, Is.EqualTo(TweenState.Idle));

			yield return new EnterPlayMode();

			Assert.That(editMode.IsDisposed, Is.True);
			Assert.That(TweenManager.Default, Is.Not.SameAs(first));
			Assert.That(Tween.ActiveCount(), Is.Zero);
			yield return new ExitPlayMode();
		}
	}
}
#endif