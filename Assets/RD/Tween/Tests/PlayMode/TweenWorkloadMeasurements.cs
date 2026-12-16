#if UNITY_INCLUDE_TESTS
using System;
using System.Diagnostics;
using NUnit.Framework;

namespace RD.Tween.Tests
{
	public sealed class TweenWorkloadMeasurements
	{
		private const int Samples = 60;
		private const float Step = 0.01f;
		private const float Duration = 100f;

		[TestCase(100, false)]
		[TestCase(1000, false)]
		[TestCase(10000, false)]
		[TestCase(100, true)]
		[TestCase(1000, true)]
		[TestCase(10000, true)]
		[Explicit]
		public void MeasureWarmTicksAndMassCompletion(int count, bool sequence)
		{
			using TweenManager manager = new TweenManager();
			Build(manager, 1, sequence);
			manager.Update(TweenUpdateType.Normal, Step, Step);
			manager.Update(TweenUpdateType.Normal, Duration * 2f, Duration * 2f);

			Stopwatch stopwatch = new Stopwatch();
			long before = GC.GetAllocatedBytesForCurrentThread();
			stopwatch.Start();
			Build(manager, count, sequence);
			stopwatch.Stop();
			long createBytes = GC.GetAllocatedBytesForCurrentThread() - before;
			double createMs = stopwatch.Elapsed.TotalMilliseconds;

			before = GC.GetAllocatedBytesForCurrentThread();
			stopwatch.Restart();
			manager.Update(TweenUpdateType.Normal, Step, Step);
			stopwatch.Stop();
			long firstTickBytes = GC.GetAllocatedBytesForCurrentThread() - before;
			double firstTickMs = stopwatch.Elapsed.TotalMilliseconds;

			before = GC.GetAllocatedBytesForCurrentThread();
			stopwatch.Restart();
			for (int sample = 0; sample < Samples; sample++)
			{
				manager.Update(TweenUpdateType.Normal, Step, Step);
			}
			stopwatch.Stop();
			long updateBytes = GC.GetAllocatedBytesForCurrentThread() - before;
			double updateMs = stopwatch.Elapsed.TotalMilliseconds / Samples;

			before = GC.GetAllocatedBytesForCurrentThread();
			stopwatch.Restart();
			manager.Update(TweenUpdateType.Normal, Duration * 2f, Duration * 2f);
			stopwatch.Stop();
			long completeBytes = GC.GetAllocatedBytesForCurrentThread() - before;
			double completeMs = stopwatch.Elapsed.TotalMilliseconds;
			Assert.That(manager.ActiveCount(), Is.Zero);

			Build(manager, count, sequence);
			manager.Update(TweenUpdateType.Normal, Step, Step);
			before = GC.GetAllocatedBytesForCurrentThread();
			stopwatch.Restart();
			int killed = manager.KillAll();
			stopwatch.Stop();
			long killBytes = GC.GetAllocatedBytesForCurrentThread() - before;
			double killMs = stopwatch.Elapsed.TotalMilliseconds;
			Assert.That(killed, Is.EqualTo(count));

			TestContext.Out.WriteLine(
				$"{count} sequence={sequence}: create {createMs:F3}ms {createBytes}B, " +
				$"first {firstTickMs:F3}ms {firstTickBytes}B, tick {updateMs:F3}ms {updateBytes}B/{Samples}, " +
				$"complete {completeMs:F3}ms {completeBytes}B, kill {killMs:F3}ms {killBytes}B");
		}

		private static void Build(TweenManager manager, int count, bool sequence)
		{
			for (int index = 0; index < count; index++)
			{
				if (sequence)
				{
					manager.Sequence()
						.Append(manager.To(null, Read, Write, 1f, Duration * 0.5f, false))
						.Append(manager.To(null, Read, Write, 2f, Duration * 0.5f, false))
						.Play();
				}
				else
				{
					manager.To(null, Read, Write, 1f, Duration);
				}
			}
		}

		private static float Read() => 0f;

		private static void Write(float value) { }
	}
}
#endif
