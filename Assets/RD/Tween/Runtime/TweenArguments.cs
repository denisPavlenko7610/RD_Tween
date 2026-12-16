using System;
using RD.Tween.Internal;
using UnityEngine;

namespace RD.Tween
{
	internal static class TweenArguments
	{
		private const int MaxVibrato = 4096;

		public static void Require(UnityEngine.Object target)
		{
			if (target == null)
			{
				throw new ArgumentNullException(nameof(target));
			}
		}

		public static void ValidateDuration(float duration)
		{
			if (!ModuleMath.IsFinite(duration) || duration < 0f)
			{
				throw new ArgumentOutOfRangeException(nameof(duration));
			}
		}

		public static void ValidateVibrato(int vibrato)
		{
			if (vibrato < 1 || vibrato > MaxVibrato)
			{
				throw new ArgumentOutOfRangeException(nameof(vibrato), vibrato, $"Vibrato must be between 1 and {MaxVibrato}.");
			}
		}

		public static void ValidateElasticity(float elasticity)
		{
			if (!ModuleMath.IsFinite(elasticity) || elasticity < 0f || elasticity > 1f)
			{
				throw new ArgumentOutOfRangeException(
					nameof(elasticity),
					elasticity,
					"Elasticity must be between zero and one."
				);
			}
		}

		public static void ValidateRandomness(float randomness)
		{
			if (!ModuleMath.IsFinite(randomness) || randomness < 0f || randomness > 1f)
			{
				throw new ArgumentOutOfRangeException(
					nameof(randomness),
					randomness,
					"Randomness must be between zero and one."
				);
			}
		}

		public static void ValidateFinite(float value, string parameterName)
		{
			if (float.IsNaN(value) || float.IsInfinity(value))
			{
				throw new ArgumentOutOfRangeException(parameterName);
			}
		}

		public static void ValidateFinite(Vector2 value, string parameterName)
		{
			ValidateFinite(value.x, parameterName);
			ValidateFinite(value.y, parameterName);
		}

		public static void ValidateFinite(Vector3 value, string parameterName)
		{
			ValidateFinite(value.x, parameterName);
			ValidateFinite(value.y, parameterName);
			ValidateFinite(value.z, parameterName);
		}

		public static void ValidateFinite(Color value, string parameterName)
		{
			ValidateFinite(value.r, parameterName);
			ValidateFinite(value.g, parameterName);
			ValidateFinite(value.b, parameterName);
			ValidateFinite(value.a, parameterName);
		}

		public static void ValidateFinite(Quaternion value, string parameterName)
		{
			ValidateFinite(value.x, parameterName);
			ValidateFinite(value.y, parameterName);
			ValidateFinite(value.z, parameterName);
			ValidateFinite(value.w, parameterName);
		}

		public static float Finite(float value, string parameterName)
		{
			ValidateFinite(value, parameterName);
			return value;
		}

		public static Vector2 Finite(Vector2 value, string parameterName)
		{
			ValidateFinite(value, parameterName);
			return value;
		}

		public static Vector3 Finite(Vector3 value, string parameterName)
		{
			ValidateFinite(value, parameterName);
			return value;
		}

		public static Color Finite(Color value, string parameterName)
		{
			ValidateFinite(value, parameterName);
			return value;
		}

		public static Quaternion NormalizeRotation(Quaternion value, string parameterName)
		{
			ValidateFinite(value, parameterName);
			double length = Math.Sqrt(
				(double)value.x * value.x + (double)value.y * value.y +
				(double)value.z * value.z + (double)value.w * value.w);
			if (length == 0d)
			{
				throw new ArgumentOutOfRangeException(parameterName, "A zero quaternion is not a rotation.");
			}

			return new Quaternion((float)(value.x / length), (float)(value.y / length),
				(float)(value.z / length), (float)(value.w / length));
		}

		public static float LerpUnclamped(float start, float end, float t)
		{
			float value = Mathf.LerpUnclamped(start, end, t);
			return ModuleMath.IsFinite(value) ? value : (float)(start + ((double)end - start) * t);
		}

		public static Vector2 LerpUnclamped(Vector2 start, Vector2 end, float t) =>
			new Vector2(LerpUnclamped(start.x, end.x, t), LerpUnclamped(start.y, end.y, t));

		public static Vector3 LerpUnclamped(Vector3 start, Vector3 end, float t) =>
			new Vector3(LerpUnclamped(start.x, end.x, t), LerpUnclamped(start.y, end.y, t), LerpUnclamped(start.z, end.z, t));

		public static Color LerpUnclamped(Color start, Color end, float t) =>
			new Color(LerpUnclamped(start.r, end.r, t), LerpUnclamped(start.g, end.g, t),
				LerpUnclamped(start.b, end.b, t), LerpUnclamped(start.a, end.a, t));
	}
}
