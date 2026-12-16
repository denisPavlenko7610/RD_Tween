using System;
using System.Threading;
using UnityEngine;

namespace RD.Tween
{
	public static class TweenAwaitableExtensions
	{
		public static async Awaitable WaitForCompletionAsync(
			this TweenCore tween,
			CancellationToken cancellationToken = default
		)
		{
			RequireStandaloneTween(tween);
			cancellationToken.ThrowIfCancellationRequested();
			int completion = tween.CompletionVersion;

			while (tween.CompletionVersion == completion && !tween.IsComplete && !tween.IsKilled && tween.CheckTargets())
			{
				await Awaitable.NextFrameAsync(cancellationToken);
				cancellationToken.ThrowIfCancellationRequested();
				RequireStandaloneTween(tween);
			}
		}

		public static async Awaitable WaitForLoopsAsync(
			this TweenCore tween,
			int loops,
			CancellationToken cancellationToken = default
		)
		{
			RequireStandaloneTween(tween);
			cancellationToken.ThrowIfCancellationRequested();
			int completion = tween.CompletionVersion;

			if (loops < 0)
			{
				throw new ArgumentOutOfRangeException(nameof(loops));
			}

			while (tween.CompletionVersion == completion && !tween.IsComplete && !tween.IsKilled && tween.CheckTargets() && tween.LoopsDone < loops)
			{
				await Awaitable.NextFrameAsync(cancellationToken);
				cancellationToken.ThrowIfCancellationRequested();
				RequireStandaloneTween(tween);
			}
		}

		private static void RequireStandaloneTween(TweenCore tween)
		{
			if (tween == null)
			{
				throw new ArgumentNullException(nameof(tween));
			}

			if (tween.IsSequenceOwned)
			{
				throw new InvalidOperationException("Await the owning sequence instead of its child tween.");
			}
		}
	}
}
