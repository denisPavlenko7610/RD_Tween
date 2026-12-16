using System;

namespace RD.Tween
{
	internal static class TweenTiming
	{
		public static int EffectiveLoops(float duration, int loops) => duration == 0f && loops < 0 ? 1 : loops;

		public static int LoopsDone(double active, float duration, int loops)
		{
			if (duration == 0f)
			{
				return EffectiveLoops(duration, loops);
			}

			if (loops > 0 && active >= (double)duration * loops)
			{
				return loops;
			}

			double completed = Math.Floor(active / duration);
			return (int)Math.Min(completed, loops > 0 ? loops : int.MaxValue);
		}

		public static double Position(double active, float duration, int loops, TweenLoopType loopType)
		{
			if (duration == 0f)
			{
				return loopType == TweenLoopType.Yoyo && (EffectiveLoops(duration, loops) & 1) == 0 ? 0d : 1d;
			}

			if (active <= 0d)
			{
				return 0d;
			}

			bool yoyo = loopType == TweenLoopType.Yoyo;
			if (loops > 0 && active >= (double)duration * loops)
			{
				return yoyo && (loops & 1) == 0 ? 0d : 1d;
			}

			if (yoyo)
			{
				double period = 2d * duration;
				double local = active % period;
				return Math.Min(local, period - local) / duration;
			}

			double remainder = active % duration;
			return remainder == 0d ? 1d : remainder / duration;
		}
	}
}
