using System;
using UnityEngine;

namespace RD.Tween
{
	internal sealed class PunchVector3Tween : TweenCore
	{
		private Func<Vector3> _getter;
		private Action<Vector3> _setter;
		private readonly Vector3 _punch;
		private readonly int _vibrato;
		private readonly float _elasticity;

		private Vector3 _start;

		public PunchVector3Tween(
			object target,
			Func<Vector3> getter,
			Action<Vector3> setter,
			Vector3 punch,
			float duration,
			int vibrato,
			float elasticity
		) : base(target)
		{
			TweenArguments.ValidateDuration(duration);
			TweenArguments.ValidateFinite(punch, nameof(punch));
			TweenArguments.ValidateVibrato(vibrato);
			TweenArguments.ValidateElasticity(elasticity);

			_getter = getter ?? throw new ArgumentNullException(nameof(getter));
			_setter = setter ?? throw new ArgumentNullException(nameof(setter));

			_punch = punch;
			Duration = duration;
			_vibrato = vibrato;
			_elasticity = elasticity;
		}

		public override float Duration { get; }

		protected override void PrepareTween()
		{
			_start = TweenArguments.Finite(_getter(), "getter");
		}

		protected override void EvaluateTween(float normalizedPosition)
		{
			float value = PunchCurve.Evaluate(normalizedPosition, _vibrato, _elasticity);

			_setter(TweenArguments.Finite(_start + _punch * value, "punch position"));
		}

		protected override void ReleaseTween()
		{
			_getter = null;
			_setter = null;
		}
	}
}
