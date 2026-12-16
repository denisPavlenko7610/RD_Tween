#if UNITY_INCLUDE_TESTS
using System;
using NUnit.Framework;

namespace RD.Tween.Tests
{
	public sealed class EaseUtilityTests
	{
		private static readonly EaseType[] MonotonicEases =
		{
			EaseType.Linear,
			EaseType.InQuad,
			EaseType.OutQuad,
			EaseType.InOutQuad,
			EaseType.InCubic,
			EaseType.OutCubic,
			EaseType.InOutCubic,
			EaseType.InQuart,
			EaseType.OutQuart,
			EaseType.InOutQuart,
			EaseType.InQuint,
			EaseType.OutQuint,
			EaseType.InOutQuint,
			EaseType.InSine,
			EaseType.OutSine,
			EaseType.InOutSine,
			EaseType.InExpo,
			EaseType.OutExpo,
			EaseType.InOutExpo,
			EaseType.InCirc,
			EaseType.OutCirc,
			EaseType.InOutCirc
		};

		private static readonly EaseType[] BackEases =
		{
			EaseType.InBack,
			EaseType.OutBack,
			EaseType.InOutBack
		};

		private static readonly EaseType[] ElasticEases =
		{
			EaseType.InElastic,
			EaseType.OutElastic,
			EaseType.InOutElastic
		};

		[Test]
		public void Evaluate_AllDefinedEases_AtZeroReturnZero()
		{
			foreach (EaseType ease in Enum.GetValues(typeof(EaseType)))
			{
				Assert.That(
					EaseUtility.Evaluate(ease, 0f),
					Is.EqualTo(0f).Within(0.0001f),
					$"Ease '{ease}' must start at zero."
				);
			}
		}

		[Test]
		public void Evaluate_AllDefinedEases_AtOneReturnOne()
		{
			foreach (EaseType ease in Enum.GetValues(typeof(EaseType)))
			{
				Assert.That(
					EaseUtility.Evaluate(ease, 1f),
					Is.EqualTo(1f).Within(0.0001f),
					$"Ease '{ease}' must end at one."
				);
			}
		}

		[TestCase(EaseType.Linear, 0.5f)]
		[TestCase(EaseType.InQuad, 0.25f)]
		[TestCase(EaseType.OutQuad, 0.75f)]
		[TestCase(EaseType.InOutQuad, 0.5f)]
		[TestCase(EaseType.InCubic, 0.125f)]
		[TestCase(EaseType.OutCubic, 0.875f)]
		[TestCase(EaseType.InOutCubic, 0.5f)]
		[TestCase(EaseType.InQuart, 0.0625f)]
		[TestCase(EaseType.OutQuart, 0.9375f)]
		[TestCase(EaseType.InOutQuart, 0.5f)]
		[TestCase(EaseType.InQuint, 0.03125f)]
		[TestCase(EaseType.OutQuint, 0.96875f)]
		[TestCase(EaseType.InOutQuint, 0.5f)]
		[TestCase(EaseType.InSine, 0.29289322f)]
		[TestCase(EaseType.OutSine, 0.70710678f)]
		[TestCase(EaseType.InOutSine, 0.5f)]
		[TestCase(EaseType.InExpo, 0.03125f)]
		[TestCase(EaseType.OutExpo, 0.96875f)]
		[TestCase(EaseType.InOutExpo, 0.5f)]
		[TestCase(EaseType.InCirc, 0.1339746f)]
		[TestCase(EaseType.OutCirc, 0.8660254f)]
		[TestCase(EaseType.InOutCirc, 0.5f)]
		[TestCase(EaseType.InBack, -0.0876975f)]
		[TestCase(EaseType.OutBack, 1.0876975f)]
		[TestCase(EaseType.InOutBack, 0.5f)]
		[TestCase(EaseType.OutBounce, 0.765625f)]
		[TestCase(EaseType.InBounce, 0.234375f)]
		[TestCase(EaseType.InOutBounce, 0.5f)]
		[TestCase(EaseType.InElastic, -0.015625f)]
		[TestCase(EaseType.OutElastic, 1.015625f)]
		[TestCase(EaseType.InOutElastic, 0.5f)]
		public void Evaluate_Midpoint_MatchesCurveShape(EaseType ease, float expected)
		{
			Assert.That(
				EaseUtility.Evaluate(ease, 0.5f),
				Is.EqualTo(expected).Within(0.0005f)
			);
		}

		[Test]
		public void Evaluate_StandardAndBounceEases_StayWithinUnitRange()
		{
			foreach (EaseType ease in MonotonicEases)
			{
				AssertRangeHolds(ease, -0.0001f, 1.0001f);
			}
		}

		[Test]
		public void Evaluate_BackEases_OvershootWithinKnownBounds()
		{
			foreach (EaseType ease in BackEases)
			{
				AssertRangeHolds(ease, -0.105f, 1.105f);
			}
		}

		[Test]
		public void Evaluate_ElasticEases_OscillateWithinKnownBounds()
		{
			foreach (EaseType ease in ElasticEases)
			{
				AssertRangeHolds(ease, -0.4f, 1.4f);
			}
		}

		[Test]
		public void Evaluate_BounceEases_StayWithinUnitRange()
		{
			AssertRangeHolds(EaseType.InBounce, -0.0001f, 1.0001f);
			AssertRangeHolds(EaseType.OutBounce, -0.0001f, 1.0001f);
			AssertRangeHolds(EaseType.InOutBounce, -0.0001f, 1.0001f);
		}

		[Test]
		public void Evaluate_MonotonicEases_AreNonDecreasing()
		{
			foreach (EaseType ease in MonotonicEases)
			{
				float previous = EaseUtility.Evaluate(ease, 0f);

				for (int sample = 1; sample <= 500; sample++)
				{
					float t = sample / 500f;
					float current = EaseUtility.Evaluate(ease, t);

					Assert.GreaterOrEqual(
						current,
						previous - 0.000001f,
						$"Ease '{ease}' decreased between {previous - 1f / 500f:F3} and {t:F3}."
					);

					previous = current;
				}
			}
		}

		[TestCase(-0.7f)]
		[TestCase(-1000f)]
		public void Evaluate_TimeBelowZero_ClampsToStart(float time)
		{
			Assert.That(EaseUtility.Evaluate(EaseType.InQuad, time), Is.EqualTo(0f).Within(0.0001f));
			Assert.That(EaseUtility.Evaluate(EaseType.Linear, time), Is.EqualTo(0f).Within(0.0001f));
		}

		[TestCase(1.9f)]
		[TestCase(1000f)]
		public void Evaluate_TimeAboveOne_ClampsToEnd(float time)
		{
			Assert.That(EaseUtility.Evaluate(EaseType.InQuad, time), Is.EqualTo(1f).Within(0.0001f));
			Assert.That(EaseUtility.Evaluate(EaseType.Linear, time), Is.EqualTo(1f).Within(0.0001f));
		}

		[Test]
		public void Evaluate_UndefinedEaseType_ThrowsArgumentOutOfRange()
		{
			Assert.Throws<ArgumentOutOfRangeException>(
				() => _ = EaseUtility.Evaluate((EaseType)999, 0.5f)
			);
		}

		private static void AssertRangeHolds(EaseType ease, float minimum, float maximum)
		{
			for (int sample = -150; sample <= 250; sample++)
			{
				float value = EaseUtility.Evaluate(ease, sample / 100f);

				Assert.That(
					value,
					Is.InRange(minimum, maximum),
					$"Ease '{ease}' produced {value} at t={sample / 100f:F2}."
				);
			}
		}
	}
}
#endif
