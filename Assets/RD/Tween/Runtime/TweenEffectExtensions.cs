using System;
using RDTween.Internal;
using UnityEngine;

namespace RDTween
{
	public static class TweenEffectExtensions
	{
		public static TweenCore JumpTo(this Transform transform, Vector3 target, float duration, float height)
		{
			TweenArguments.Require(transform);

			return Jump(transform, () => transform.position, value => transform.position = value, target, duration, height);
		}

		public static TweenCore LocalJumpTo(this Transform transform, Vector3 target, float duration, float height)
		{
			TweenArguments.Require(transform);

			return Jump(transform, () => transform.localPosition, value => transform.localPosition = value, target, duration, height);
		}

		public static TweenCore PunchPosition(
			this Transform transform,
			Vector3 punch,
			float duration,
			int vibrato = 8,
			float elasticity = 1f
		)
		{
			TweenArguments.Require(transform);

			return Punch(transform, () => transform.position, value => transform.position = value, punch, duration, vibrato, elasticity);
		}

		public static TweenCore PunchLocalPosition(
			this Transform transform,
			Vector3 punch,
			float duration,
			int vibrato = 8,
			float elasticity = 1f
		)
		{
			TweenArguments.Require(transform);

			return Punch(transform, () => transform.localPosition, value => transform.localPosition = value, punch, duration, vibrato, elasticity);
		}

		public static TweenCore PunchScale(
			this Transform transform,
			Vector3 punch,
			float duration,
			int vibrato = 8,
			float elasticity = 1f
		)
		{
			TweenArguments.Require(transform);

			return Punch(transform, () => transform.localScale, value => transform.localScale = value, punch, duration, vibrato, elasticity);
		}

		public static TweenCore PunchRotation(
			this Transform transform,
			Vector3 punchEuler,
			float duration,
			int vibrato = 8,
			float elasticity = 1f
		)
		{
			TweenArguments.Require(transform);
			ValidatePunch(punchEuler, vibrato, elasticity);

			return Start(new EffectTween<Quaternion>(
				transform,
				duration,
				() => transform.localRotation,
				value => transform.localRotation = value,
				(start, t) =>
				{
					Vector3 euler = TweenArguments.Finite(punchEuler * PunchAmount(t, vibrato, elasticity), "punch rotation");
					return TweenArguments.NormalizeRotation(start * Quaternion.Euler(euler), "punch rotation");
				}
			));
		}

		public static TweenCore ShakePosition(
			this Transform transform,
			Vector3 strength,
			float duration,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		)
		{
			TweenArguments.Require(transform);

			return Shake(transform, () => transform.position, value => transform.position = value, strength, duration, vibrato, randomness, seed);
		}

		public static TweenCore ShakePosition(
			this Transform transform,
			float strength,
			float duration,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		) =>
			transform.ShakePosition(Vector3.one * strength, duration, vibrato, randomness, seed);

		public static TweenCore ShakeLocalPosition(
			this Transform transform,
			Vector3 strength,
			float duration,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		)
		{
			TweenArguments.Require(transform);

			return Shake(transform, () => transform.localPosition, value => transform.localPosition = value, strength, duration, vibrato, randomness, seed);
		}

		public static TweenCore ShakeScale(
			this Transform transform,
			Vector3 strength,
			float duration,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		)
		{
			TweenArguments.Require(transform);

			return Shake(transform, () => transform.localScale, value => transform.localScale = value, strength, duration, vibrato, randomness, seed);
		}

		public static TweenCore ShakeRotation(
			this Transform transform,
			Vector3 strengthEuler,
			float duration,
			int vibrato = 10,
			float randomness = 1f,
			int seed = 0
		)
		{
			TweenArguments.Require(transform);
			Vector3[] samples = BuildShake(strengthEuler, vibrato, randomness, seed);

			return Start(new EffectTween<Quaternion>(
				transform,
				duration,
				() => transform.localRotation,
				value => transform.localRotation = value,
				(start, t) => t >= 1f
					? start
					: TweenArguments.NormalizeRotation(start * Quaternion.Euler(ShakeOffset(samples, strengthEuler, t)), "shake rotation")
			));
		}

		private static TweenCore Jump(
			Transform transform,
			Func<Vector3> read,
			Action<Vector3> write,
			Vector3 target,
			float duration,
			float height
		)
		{
			TweenArguments.ValidateFinite(target, nameof(target));
			if (!ModuleMath.IsFinite(height))
			{
				throw new ArgumentOutOfRangeException(nameof(height));
			}

			return Start(new EffectTween<Vector3>(
				transform,
				duration,
				() => TweenArguments.Finite(read(), "position"),
				write,
				(start, progress) =>
				{
					float t = Mathf.Clamp01(progress);
					Vector3 value = t == 1f ? target : TweenArguments.LerpUnclamped(start, target, t);
					if (t > 0f && t < 1f)
					{
						value.y += Mathf.Sin(t * Mathf.PI) * height;
					}

					return TweenArguments.Finite(value, "jump position");
				}
			));
		}

		private static TweenCore Punch(
			Transform transform,
			Func<Vector3> read,
			Action<Vector3> write,
			Vector3 punch,
			float duration,
			int vibrato,
			float elasticity
		)
		{
			ValidatePunch(punch, vibrato, elasticity);

			return Start(new EffectTween<Vector3>(
				transform,
				duration,
				() => TweenArguments.Finite(read(), "getter"),
				write,
				(start, t) => TweenArguments.Finite(start + punch * PunchAmount(t, vibrato, elasticity), "punch position")
			));
		}

		private static TweenCore Shake(
			Transform transform,
			Func<Vector3> read,
			Action<Vector3> write,
			Vector3 strength,
			float duration,
			int vibrato,
			float randomness,
			int seed
		)
		{
			Vector3[] samples = BuildShake(strength, vibrato, randomness, seed);

			return Start(new EffectTween<Vector3>(
				transform,
				duration,
				() => TweenArguments.Finite(read(), "getter"),
				write,
				(start, t) => t >= 1f
					? start
					: TweenArguments.Finite(start + ShakeOffset(samples, strength, t), "shake position")
			));
		}

		private static void ValidatePunch(Vector3 punch, int vibrato, float elasticity)
		{
			TweenArguments.ValidateFinite(punch, nameof(punch));
			TweenArguments.ValidateVibrato(vibrato);
			TweenArguments.ValidateElasticity(elasticity);
		}

		// Decaying sine; zero at both ends.
		private static float PunchAmount(float progress, int vibrato, float elasticity)
		{
			float t = Mathf.Clamp01(progress);
			if (t is <= 0f or >= 1f)
			{
				return 0f;
			}

			float decay = 1f - t;
			return Mathf.Sin(t * vibrato * Mathf.PI * 2f) * Mathf.Lerp(decay * decay * decay, decay, elasticity);
		}

		private static Vector3[] BuildShake(Vector3 strength, int vibrato, float randomness, int seed)
		{
			TweenArguments.ValidateFinite(strength, nameof(strength));
			TweenArguments.ValidateVibrato(vibrato);
			TweenArguments.ValidateRandomness(randomness);

			return ShakeSamples.Build(vibrato, randomness, seed);
		}

		private static Vector3 ShakeOffset(Vector3[] samples, Vector3 strength, float progress)
		{
			float t = Mathf.Clamp01(progress);
			return Vector3.Scale(ShakeSamples.Evaluate(samples, t), strength) * (1f - t);
		}

		private static TweenCore Start(TweenCore tween)
		{
			tween.Manager = TweenManager.Default;
			tween.AutoPlay();
			return tween;
		}
	}
}
