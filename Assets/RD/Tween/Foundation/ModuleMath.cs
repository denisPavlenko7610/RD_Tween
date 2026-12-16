using System;

namespace RD.Tween.Internal
{
	public static class ModuleMath
	{
		public const double Epsilon = 0.000000001d;

		public static bool IsFinite(double value)
			=> !double.IsNaN(value) && !double.IsInfinity(value);

		public static bool IsFinite(float value)
			=> !float.IsNaN(value) && !float.IsInfinity(value);

		public static bool IsFiniteNonNegative(double value)
			=> IsFinite(value) && value >= 0d;

		public static bool IsFiniteNonNegative(float value)
			=> IsFinite(value) && value >= 0f;

		public static bool IsFinitePositive(double value)
			=> IsFinite(value) && value > 0d;

		public static bool IsFinitePositive(float value)
			=> IsFinite(value) && value > 0f;

		public static bool IsAtLeast(
			double value,
			double threshold,
			double absoluteTolerance
		)
		{
			if (!IsFiniteNonNegative(absoluteTolerance))
			{
				throw new ArgumentOutOfRangeException(
					nameof(absoluteTolerance),
					absoluteTolerance,
					"Absolute tolerance must be finite and non-negative."
				);
			}

			if (!IsFinite(value) || !IsFinite(threshold))
			{
				return value >= threshold;
			}

			return value >= threshold || threshold - value <= absoluteTolerance;
		}
	}
}
