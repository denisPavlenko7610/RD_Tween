using UnityEngine;
using UnityEngine.UI;

namespace RD.Tween
{
	public static class TweenUGUIExtensions
	{
		public static PropertyTween<Color> ColorTo(this Graphic graphic, Color target, float duration, bool autoPlay = true)
		{
			TweenArguments.Require(graphic);

			return Tween.To(
				graphic,
				() => graphic.color,
				value =>
					graphic.color =
						value,
				target,
				duration,
				autoPlay
			);
		}

		public static PropertyTween<float> FadeTo(this Graphic graphic, float target, float duration, bool autoPlay = true)
		{
			TweenArguments.Require(graphic);

			return Tween.To(
				graphic,
				() => graphic.color.a,
				value =>
				{
					Color color =
						graphic.color;

					color.a =
						value;

					graphic.color =
						color;
				},
				target,
				duration,
				autoPlay
			);
		}

		public static PropertyTween<float> FillAmountTo(this Image image, float target, float duration, bool autoPlay = true)
		{
			TweenArguments.Require(image);

			return Tween.To(
				image,
				() => image.fillAmount,
				value =>
					image.fillAmount =
						value,
				target,
				duration,
				autoPlay
			);
		}
	}
}
