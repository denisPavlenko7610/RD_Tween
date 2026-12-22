using System;
using System.Threading;
using UnityEngine;

namespace RDTween
{
	public static class TweenAwaitableExtensions
	{
		/// <summary>Like <c>await tween</c>, with cancellation. Cancelling stops only the wait.</summary>
		public static async Awaitable WaitForCompletionAsync(
			this TweenCore tween,
			CancellationToken cancellationToken = default
		)
		{
			if (tween == null)
			{
				throw new ArgumentNullException(nameof(tween));
			}

			TweenAwaiter awaiter = tween.GetAwaiter();
			cancellationToken.ThrowIfCancellationRequested();

			if (awaiter.IsCompleted || !tween.CheckTargets())
			{
				return;
			}

			AwaitableCompletionSource source = new AwaitableCompletionSource();
			Action finished = () => source.TrySetResult();
			tween.AddContinuation(finished);

			// The synchronization context keeps a cancellation from another thread on the main thread.
			using (cancellationToken.Register(() => source.TrySetCanceled(), useSynchronizationContext: true))
			{
				try
				{
					await source.Awaitable;
				}
				finally
				{
					tween.RemoveContinuation(finished);
				}
			}
		}
	}
}
