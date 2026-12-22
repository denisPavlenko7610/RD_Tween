#if RD_TWEEN_AUDIO
using UnityEngine;

namespace RDTween
{
	public static class TweenAudioExtensions
	{
		public static PropertyTween<float> VolumeTo(this AudioSource source, float target, float duration)
		{
			TweenArguments.Require(source);

			return TweenManager.Default.To(
				source,
				static state => ((AudioSource)state).volume,
				static (state, value) => ((AudioSource)state).volume = value,
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<float> PitchTo(this AudioSource source, float target, float duration)
		{
			TweenArguments.Require(source);

			return TweenManager.Default.To(
				source,
				static state => ((AudioSource)state).pitch,
				static (state, value) => ((AudioSource)state).pitch = value,
				target,
				duration,
				TweenValues.Float
			);
		}
	}
}
#endif
