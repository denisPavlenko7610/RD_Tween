using System;

namespace RD.Tween
{
	public sealed class PropertyTween<T> : TweenCore
	{
		private Func<T> _getter;

		private Action<T> _setter;

		private readonly T _targetValue;

		private readonly float _duration;

		private readonly Func<T, T, float, T> _interpolate;

		private readonly Func<T, T, T> _add;

		private EaseType _ease = EaseType.OutQuad;

		private bool _relative;

		private bool _hasFrom;

		private T _from;

		private T _baseline;

		private T _start;

		private T _end;

		private readonly Func<T, string, T> _validate;

		private bool _endpointsDirty = true;

		internal PropertyTween(
			object target,
			Func<T> getter,
			Action<T> setter,
			T targetValue,
			float duration,
			Func<T, T, float, T> interpolate,
			Func<T, T, T> add,
			Func<T, string, T> validate
		) : base(target)
		{
			if (float.IsNaN(duration) || float.IsInfinity(duration) || duration < 0f)
			{
				throw new ArgumentOutOfRangeException(nameof(duration));
			}

			_getter = getter ?? throw new ArgumentNullException(nameof(getter));
			_setter = setter ?? throw new ArgumentNullException(nameof(setter));

			_validate = validate;
			_targetValue = _validate(targetValue, nameof(targetValue));
			_duration = duration;

			_interpolate = interpolate ?? throw new ArgumentNullException(nameof(interpolate));
			_add = add;
		}

		public override float Duration => _duration;

		public PropertyTween<T> SetEase(EaseType ease)
		{
			EnsureCanConfigure();

			if (!Enum.IsDefined(typeof(EaseType), ease))
			{
				throw new ArgumentOutOfRangeException(nameof(ease));
			}

			_ease = ease;

			return this;
		}

		public PropertyTween<T> SetRelative(bool relative = true)
		{
			EnsureCanConfigure();

			if (relative && _add == null)
			{
				throw new InvalidOperationException($"Relative tweening is not supported for '{typeof(T).Name}'.");
			}

			_relative = relative;
			_endpointsDirty = true;

			return this;
		}

		public PropertyTween<T> From(T value)
		{
			EnsureCanConfigure();

			_from = _validate(value, nameof(value));
			_hasFrom = true;
			_endpointsDirty = true;



			return this;
		}

		protected override void PrepareTween()
		{
			_baseline = _validate(_getter(), "getter");
			if (CanWriteValue)
			{
				RefreshEndpoints();
			}
		}

		protected override void EvaluateTween(float normalizedPosition)
		{
			RefreshEndpoints();
			float eased = EaseUtility.EvaluateUnitInterval(_ease, normalizedPosition);
			T result = eased == 0f ? _start : eased == 1f ? _end : _interpolate(_start, _end, eased);
			_setter(_validate(result, "interpolation"));
		}

		protected override void RestoreSequenceBaseline()
		{
			if (CanWriteValue)
			{
				_setter(_baseline);
			}
		}

		protected override void ReleaseTween()
		{
			_getter = null;
			_setter = null;
		}

		private void RefreshEndpoints()
		{
			if (!_endpointsDirty)
			{
				return;
			}

			_start = _hasFrom ? _from : _baseline;
			_end = _relative ? _validate(_add(_start, _targetValue), "relative end value") : _targetValue;
			_endpointsDirty = false;
		}
	}
}
