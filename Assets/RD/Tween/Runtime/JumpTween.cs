using System;
using RD.Tween.Internal;
using UnityEngine;

namespace RD.Tween
{
	internal sealed class JumpTween : TweenCore
	{
		private Transform _transform;
		private readonly Vector3 _target;
		private readonly float _duration;
		private readonly float _height;
		private readonly bool _local;

		private Vector3 _start;

		public JumpTween(Transform transform, Vector3 target, float duration, float height, bool local)
			: base(transform)
		{
			TweenArguments.ValidateDuration(duration);
			TweenArguments.ValidateFinite(target, nameof(target));

			if (!ModuleMath.IsFinite(height))
			{
				throw new ArgumentOutOfRangeException(nameof(height));
			}

			_transform = transform;
			_target = target;
			_duration = duration;
			_height = height;
			_local = local;
		}

		public override float Duration => _duration;

		protected override void PrepareTween()
		{
			_start = TweenArguments.Finite(_local ? _transform.localPosition : _transform.position, "position");
		}

		protected override void EvaluateTween(float normalizedPosition)
		{
			float t = Mathf.Clamp01(normalizedPosition);
			Vector3 value = t == 1f ? _target : TweenArguments.LerpUnclamped(_start, _target, t);

			if (t > 0f && t < 1f)
			{
				value.y += Mathf.Sin(t * Mathf.PI) * _height;
			}

			TweenArguments.ValidateFinite(value, "jump position");

			if (_local)
			{
				_transform.localPosition = value;
			}
			else
			{
				_transform.position = value;
			}
		}

		protected override void ReleaseTween()
		{
			_transform = null;
		}
	}
}
