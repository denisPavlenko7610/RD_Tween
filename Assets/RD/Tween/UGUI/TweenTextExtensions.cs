using System;
using TMPro;
using UnityEngine;

namespace RDTween
{
	// Color and fade come from the Graphic extensions.
	public static class TweenTextExtensions
	{
		private const int AllVisible = 99999;

		// Hides the text right away and reveals it character by character.
		// The tweened value is the revealed share, so the length is read while the text is on screen.
		public static PropertyTween<float> TypewriterTo(this TMP_Text text, float duration)
		{
			TweenArguments.Require(text);

			PropertyTween<float> tween = TweenManager.Default.To(
				text,
				static _ => 0f,
				static (state, share) =>
				{
					TMP_Text label = (TMP_Text)state;
					// Text set after the reveal must not stay cut off.
					label.maxVisibleCharacters = share >= 1f
						? AllVisible
						: Mathf.FloorToInt(share * label.textInfo.characterCount);
				},
				1f,
				duration,
				TweenValues.Float
			).SetEase(EaseType.Linear);
			text.maxVisibleCharacters = 0;
			text.ForceMeshUpdate();
			return tween;
		}

		// Counts a number in the text; the format is a .NET format string such as "Score: {0:N0}".
		public static PropertyTween<int> CountTo(this TMP_Text text, int from, int to, float duration, string format = "{0}")
		{
			TweenArguments.Require(text);
			Counter state = new Counter
			{
				Text = text,
				Format = format ?? throw new ArgumentNullException(nameof(format)),
				From = from
			};

			PropertyTween<int> tween = TweenManager.Default.To(
				state,
				static s => ((Counter)s).From,
				static (s, value) =>
				{
					Counter counter = (Counter)s;
					if (counter.Shown != value)
					{
						counter.Shown = value;
						counter.Text.text = string.Format(counter.Format, value);
					}
				},
				to,
				duration,
				TweenValues.Int
			);
			tween.Own(text);
			return tween;
		}

		private sealed class Counter
		{
			public TMP_Text Text;
			public string Format;
			public int From;
			public int? Shown;
		}
	}
}
