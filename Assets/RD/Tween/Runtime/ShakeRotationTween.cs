using UnityEngine;

namespace RD.Tween
{
	internal sealed class ShakeRotationTween : TweenCore
	{
		private Transform _transform;
		private readonly Vector3 _strength;
		private Vector3[] _samples;

		private Quaternion _start;

		public ShakeRotationTween(
			Transform transform,
			Vector3 strength,
			float duration,
			int vibrato,
			float randomness,
			int seed
		) : base(transform)
		{
			TweenArguments.ValidateDuration(duration);
			TweenArguments.ValidateFinite(strength, nameof(strength));
			TweenArguments.ValidateVibrato(vibrato);
			TweenArguments.ValidateRandomness(randomness);

			_transform = transform;
			_strength = strength;
			Duration = duration;
			_samples = ShakeSamples.Build(vibrato, randomness, seed);
		}

		public override float Duration { get; }

		protected override void PrepareTween()
		{
			_start = _transform.localRotation;
		}

		protected override void EvaluateTween(float normalizedPosition)
		{
			float t = Mathf.Clamp01(normalizedPosition);

			if (t >= 1f)
			{
				_transform.localRotation = _start;
				return;
			}

			Vector3 direction = ShakeSamples.Evaluate(_samples, t);
			Vector3 euler = Vector3.Scale(direction, _strength) * (1f - t);

			_transform.localRotation = TweenArguments.NormalizeRotation(_start * Quaternion.Euler(euler), "shake rotation");
		}

		protected override void ReleaseTween()
		{
			_transform = null;
			_samples = null;
		}
	}
}
