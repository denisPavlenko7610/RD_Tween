using System;
using System.Runtime.CompilerServices;

namespace RDTween
{
	/// <summary>
	/// Makes <c>await tween</c> work. Resumes on completion or kill without polling.
	/// </summary>
	public readonly struct TweenAwaiter : INotifyCompletion
	{
		private readonly TweenCore _tween;

		internal TweenAwaiter(TweenCore tween) => _tween = tween;

		public bool IsCompleted => _tween.IsComplete || _tween.IsKilled;

		public void OnCompleted(Action continuation) => _tween.AddContinuation(continuation);

		public void GetResult()
		{
		}
	}
}
