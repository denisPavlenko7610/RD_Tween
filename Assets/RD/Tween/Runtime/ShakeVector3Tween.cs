using System;
using UnityEngine;

namespace RD.Tween
{
	internal sealed class ShakeVector3Tween : TweenCore
	{
		private Func<Vector3> _getter;
		private Action<Vector3> _setter;
		private readonly Vector3 _strength;
		private Vector3[] _samples;

		private Vector3 _start;

		public ShakeVector3Tween(
			object target,
			Func<Vector3> getter,
			Action<Vector3> setter,
			Vector3 strength,
			float duration,
			int vibrato,
			float randomness,
			int seed
		) : base(target)
		{
			TweenArguments.ValidateDuration(duration);
			TweenArguments.ValidateFinite(strength, nameof(strength));
			TweenArguments.ValidateVibrato(vibrato);
			TweenArguments.ValidateRandomness(randomness);

			_getter = getter ?? throw new ArgumentNullException(nameof(getter));
			_setter = setter ?? throw new ArgumentNullException(nameof(setter));

			_strength = strength;
			Duration = duration;
			_samples = ShakeSamples.Build(vibrato, randomness, seed);
		}

		public override float Duration { get; }

		protected override void PrepareTween()
		{
			_start = TweenArguments.Finite(_getter(), "getter");
		}

		protected override void EvaluateTween(float normalizedPosition)
		{
			float t = Mathf.Clamp01(normalizedPosition);

			if (t >= 1f)
			{
				_setter(_start);
				return;
			}

			Vector3 direction = ShakeSamples.Evaluate(_samples, t);
			Vector3 offset = Vector3.Scale(direction, _strength) * (1f - t);

			_setter(TweenArguments.Finite(_start + offset, "shake position"));
		}

		protected override void ReleaseTween()
		{
			_getter = null;
			_setter = null;
			_samples = null;
		}
	}
}
