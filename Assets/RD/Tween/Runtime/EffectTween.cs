using System;

namespace RDTween
{
	// Jump, punch and shake: capture the start value once, then write a pure function of (start, progress).
	// The function must return the start value at progress 0 so sequences can restore it.
	internal sealed class EffectTween<T> : TweenCore
	{
		private Func<T> _read;
		private Action<T> _write;
		private Func<T, float, T> _sample;
		private readonly float _duration;

		private T _start;

		public EffectTween(object target, float duration, Func<T> read, Action<T> write, Func<T, float, T> sample)
			: base(target)
		{
			TweenArguments.ValidateDuration(duration);

			_duration = duration;
			_read = read;
			_write = write;
			_sample = sample;
		}

		public override float Duration => _duration;

		protected override void PrepareTween() => _start = _read();

		protected override void EvaluateTween(float normalizedPosition) => _write(_sample(_start, normalizedPosition));

		protected override void ReleaseTween()
		{
			_read = null;
			_write = null;
			_sample = null;
		}
	}
}
