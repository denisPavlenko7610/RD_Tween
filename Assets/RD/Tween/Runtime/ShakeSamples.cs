using UnityEngine;

namespace RD.Tween
{
	internal static class ShakeSamples
	{
		private const uint LcgMultiplier = 1664525u;
		private const uint LcgIncrement = 1013904223u;
		private const uint UpperBitsMask = 0x00FFFFFFu;
		private const int UpperBitsShift = 8;
		private const float UpperBitsScale = 0xFFFFFF;
		private const uint GoldenRatioSeed = 0x9E3779B9u;
		private const int AxisDirectionCount = 6;
		private const float SqrMagnitudeEpsilon = 0.000001f;
		private const float DirectionFlipDot = 0.85f;

		public static Vector3[] Build(int vibrato, float randomness, int seed)
		{
			Vector3[] result = new Vector3[vibrato + 2];
			uint state = seed == 0 ? GoldenRatioSeed : unchecked((uint)seed);
			Vector3 previous = Vector3.zero;

			for (int index = 0; index < vibrato; index++)
			{
				Vector3 random = NextUnitVector(ref state);
				Vector3 structured = StructuredDirection(index);
				Vector3 direction = Vector3.Lerp(structured, random, randomness);

				if (direction.sqrMagnitude > SqrMagnitudeEpsilon)
				{
					direction.Normalize();
				}

				if (index > 0 && Vector3.Dot(previous, direction) > DirectionFlipDot)
				{
					direction = -direction;
				}

				result[index + 1] = direction;
				previous = direction;
			}

			result[^1] = Vector3.zero;

			return result;
		}

		public static Vector3 Evaluate(Vector3[] samples, float normalizedPosition)
		{
			if (samples.Length <= 1)
			{
				return Vector3.zero;
			}

			float position = normalizedPosition * (samples.Length - 1);
			int from = Mathf.Min(Mathf.FloorToInt(position), samples.Length - 1);
			int to = Mathf.Min(from + 1, samples.Length - 1);
			float smooth = Mathf.SmoothStep(0f, 1f, position - from);

			return Vector3.LerpUnclamped(samples[from], samples[to], smooth);
		}

		private static Vector3 StructuredDirection(int index)
		{
			return (index % AxisDirectionCount) switch
			{
				0 => Vector3.right,
				1 => Vector3.up,
				2 => Vector3.forward,
				3 => Vector3.left,
				4 => Vector3.down,
				_ => Vector3.back
			};
		}

		private static Vector3 NextUnitVector(ref uint state)
		{
			float x = NextSigned(ref state);
			float y = NextSigned(ref state);
			float z = NextSigned(ref state);

			Vector3 value = new Vector3(x, y, z);

			return value.sqrMagnitude < SqrMagnitudeEpsilon ? Vector3.right : value.normalized;
		}

		private static float NextSigned(ref uint state)
		{
			state = unchecked(state * LcgMultiplier + LcgIncrement);

			uint value = (state >> UpperBitsShift) & UpperBitsMask;
			float normalized = value / UpperBitsScale;

			return normalized * 2f - 1f;
		}
	}
}
