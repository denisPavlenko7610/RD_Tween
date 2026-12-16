using UnityEngine;

namespace RD.Tween
{
	internal sealed class PunchRotationTween : TweenCore
	{
		private Transform _transform;
		private readonly Vector3 _punch;
		private readonly int _vibrato;
		private readonly float _elasticity;

		private Quaternion _start;

		public PunchRotationTween(Transform transform, Vector3 punch, float duration, int vibrato, float elasticity)
			: base(transform)
		{
			TweenArguments.ValidateDuration(duration);
			TweenArguments.ValidateFinite(punch, nameof(punch));
			TweenArguments.ValidateVibrato(vibrato);
			TweenArguments.ValidateElasticity(elasticity);

			_transform = transform;
			_punch = punch;
			Duration = duration;
			_vibrato = vibrato;
			_elasticity = elasticity;
		}

		public override float Duration { get; }

		protected override void PrepareTween()
		{
			_start = _transform.localRotation;
		}

		protected override void EvaluateTween(float normalizedPosition)
		{
			float amount = PunchCurve.Evaluate(normalizedPosition, _vibrato, _elasticity);

			_transform.localRotation = TweenArguments.NormalizeRotation(_start * Quaternion.Euler(TweenArguments.Finite(_punch * amount, "punch rotation")), "punch rotation");
		}

		protected override void ReleaseTween()
		{
			_transform = null;
		}
	}
}
