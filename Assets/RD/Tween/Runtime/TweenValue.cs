using System;
using UnityEngine;

namespace RDTween
{
	// Per-type math, created once so that starting a tween allocates no extra delegates.
	internal sealed class TweenValue<T>
	{
		public readonly Func<T, T, float, T> Interpolate;
		public readonly Func<T, T, T> Add;
		public readonly Func<T, string, T> Validate;
		// Length of the way between two values, for speed-based tweens.
		public readonly Func<T, T, float> Distance;

		public TweenValue(Func<T, T, float, T> interpolate, Func<T, T, T> add, Func<T, string, T> validate,
			Func<T, T, float> distance)
		{
			Interpolate = interpolate;
			Add = add;
			Validate = validate;
			Distance = distance;
		}
	}

	internal static class TweenValues
	{
		public static readonly TweenValue<float> Float =
			new(TweenArguments.LerpUnclamped, (a, b) => a + b, TweenArguments.Finite, (a, b) => Math.Abs(b - a));

		public static readonly TweenValue<int> Int = new(
			(a, b, t) => (int)Math.Clamp(Math.Round(a + ((double)b - a) * t), int.MinValue, int.MaxValue),
			(a, b) => a + b,
			(value, _) => value,
			(a, b) => Math.Abs((float)b - a));

		public static readonly TweenValue<Vector2> Vector2 =
			new(TweenArguments.LerpUnclamped, (a, b) => a + b, TweenArguments.Finite, (a, b) => UnityEngine.Vector2.Distance(a, b));

		public static readonly TweenValue<Vector3> Vector3 =
			new(TweenArguments.LerpUnclamped, (a, b) => a + b, TweenArguments.Finite, (a, b) => UnityEngine.Vector3.Distance(a, b));

		public static readonly TweenValue<Color> Color =
			new(TweenArguments.LerpUnclamped, (a, b) => a + b, TweenArguments.Finite, (a, b) => UnityEngine.Vector4.Distance(a, b));

		public static readonly TweenValue<Quaternion> Quaternion =
			new(UnityEngine.Quaternion.SlerpUnclamped, (a, b) => a * b, TweenArguments.NormalizeRotation, UnityEngine.Quaternion.Angle);
	}
}
