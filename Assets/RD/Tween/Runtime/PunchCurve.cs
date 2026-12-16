using UnityEngine;

namespace RD.Tween
{
	internal static class PunchCurve
	{
		public static float Evaluate(float normalizedPosition, int vibrato, float elasticity)
		{
			float t = Mathf.Clamp01(normalizedPosition);

			if (t is <= 0f or >= 1f)
			{
				return 0f;
			}

			float oscillation = Mathf.Sin(t * vibrato * Mathf.PI * 2f);
			float decay = 1f - t;
			float damping = Mathf.Lerp(decay * decay * decay, decay, elasticity);

			return oscillation * damping;
		}
	}
}
