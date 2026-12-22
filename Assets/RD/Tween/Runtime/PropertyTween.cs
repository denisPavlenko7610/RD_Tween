using System;
using UnityEngine;

namespace RDTween
{
	public sealed class PropertyTween<T> : TweenCore<PropertyTween<T>>
	{
		// Either the user's getter and setter, or a state object with static accessors (no closures).
		private Func<T> _getter;
		private Action<T> _setter;
		private object _state;
		private Func<object, T> _read;
		private Action<object, T> _write;

		private readonly T _targetValue;
		private float _duration;
		// Units per second once SetSpeedBased is on.
		private float? _rate;
		// Replaces the value distance, e.g. with the length of a path.
		internal Func<float> Length { get; set; }
		private readonly TweenValue<T> _value;

		private EaseType _ease = EaseType.OutQuad;
		private Func<float, float> _customEase;
		private bool _relative;
		private bool _hasFrom;
		private T _from;
		private T _baseline;
		private T _start;
		private T _end;
		private bool _endpointsDirty = true;

		internal PropertyTween(
			object target,
			Func<T> getter,
			Action<T> setter,
			T targetValue,
			float duration,
			TweenValue<T> value
		) : this(target, targetValue, duration, value)
		{
			_getter = getter ?? throw new ArgumentNullException(nameof(getter));
			_setter = setter ?? throw new ArgumentNullException(nameof(setter));
		}

		internal PropertyTween(
			object state,
			Func<object, T> read,
			Action<object, T> write,
			T targetValue,
			float duration,
			TweenValue<T> value
		) : this(state, targetValue, duration, value)
		{
			_state = state;
			_read = read;
			_write = write;
		}

		private PropertyTween(object target, T targetValue, float duration, TweenValue<T> value) : base(target)
		{
			TweenArguments.ValidateDuration(duration);

			_value = value;
			_targetValue = value.Validate(targetValue, nameof(targetValue));
			_duration = duration;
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
			_customEase = null;

			return this;
		}

		// The function maps progress 0..1 to an interpolation factor; its ends are used as they are.
		public PropertyTween<T> SetEase(Func<float, float> ease)
		{
			EnsureCanConfigure();
			_customEase = ease ?? throw new ArgumentNullException(nameof(ease));

			return this;
		}

		public PropertyTween<T> SetEase(AnimationCurve curve)
		{
			if (curve == null)
			{
				throw new ArgumentNullException(nameof(curve));
			}

			return SetEase(curve.Evaluate);
		}

		// Treats the duration passed to the factory as speed: units (or degrees) per second,
		// measured from the value the property has now.
		public PropertyTween<T> SetSpeedBased()
		{
			EnsureCanConfigure();
			if (_rate == null)
			{
				if (_duration <= 0f)
				{
					throw new InvalidOperationException("A speed-based tween needs a speed above zero.");
				}

				_rate = _duration;
				Measure();
			}

			return this;
		}

		public PropertyTween<T> SetRelative(bool relative = true)
		{
			EnsureCanConfigure();

			if (relative && _value.Add == null)
			{
				throw new InvalidOperationException($"Relative tweening is not supported for '{typeof(T).Name}'.");
			}

			_relative = relative;
			_endpointsDirty = true;
			Measure();

			return this;
		}

		public PropertyTween<T> From(T value)
		{
			EnsureCanConfigure();

			_from = _value.Validate(value, nameof(value));
			_hasFrom = true;
			_endpointsDirty = true;
			Measure();

			return this;
		}

		internal override bool SupportsIncremental => true;

		protected override void PrepareTween()
		{
			_baseline = _value.Validate(_getter != null ? _getter() : _read(_state), "getter");
			if (CanWriteValue)
			{
				RefreshEndpoints();
			}
		}

		protected override void EvaluateTween(float normalizedPosition)
		{
			RefreshEndpoints();
			float eased = _customEase != null
				? TweenArguments.Finite(_customEase(normalizedPosition), "ease")
				: EaseUtility.EvaluateUnitInterval(_ease, normalizedPosition);
			// Unclamped interpolation turns the cycle index into the Incremental offset.
			eased += CurrentCycle;
			T result = eased == 0f ? _start : eased == 1f ? _end : _value.Interpolate(_start, _end, eased);
			Write(_value.Validate(result, "interpolation"));
		}

		protected override void RestoreSequenceBaseline()
		{
			if (CanWriteValue)
			{
				Write(_baseline);
			}
		}

		protected override void ReleaseTween()
		{
			_getter = null;
			_setter = null;
			_customEase = null;
			Length = null;
			_state = null;
			_read = null;
			_write = null;
		}

		private void Measure()
		{
			if (_rate == null)
			{
				return;
			}

			float length;
			if (Length != null)
			{
				length = Length();
			}
			else
			{
				T start = _hasFrom ? _from : _value.Validate(_getter != null ? _getter() : _read(_state), "getter");
				T end = _relative ? _value.Add(start, _targetValue) : _targetValue;
				length = _value.Distance(start, end);
			}

			_duration = TweenArguments.Finite(length / _rate.Value, "speed-based duration");
		}

		private void Write(T value)
		{
			if (_setter != null)
			{
				_setter(value);
			}
			else
			{
				_write(_state, value);
			}
		}

		private void RefreshEndpoints()
		{
			if (!_endpointsDirty)
			{
				return;
			}

			_start = _hasFrom ? _from : _baseline;
			_end = _relative ? _value.Validate(_value.Add(_start, _targetValue), "relative end value") : _targetValue;
			_endpointsDirty = false;
		}
	}
}
