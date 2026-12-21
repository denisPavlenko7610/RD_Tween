using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace RD.Tween.Examples
{
	/// <summary>Small factory helpers that keep the page code readable.</summary>
	internal static class ShowcaseUI
	{
		/// <summary>True when the player starts with -hide-stats (or while recording a trailer): hides FPS and frame-time readouts.</summary>
		public static bool HideStats { get; } = HasArg("-hide-stats") || HasArg("-showcase-record");

		private static bool HasArg(string name) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), name) >= 0;

		public static readonly Color Background = new(0.059f, 0.071f, 0.133f);
		public static readonly Color Accent = new(0.486f, 0.361f, 1f);
		public static readonly Color Cyan = new(0.224f, 0.776f, 0.957f);
		public static readonly Color Green = new(0.239f, 0.863f, 0.592f);
		public static readonly Color Amber = new(1f, 0.71f, 0.278f);
		public static readonly Color Pink = new(1f, 0.361f, 0.478f);
		public static readonly Color Muted = new(0.55f, 0.58f, 0.7f);

		public static readonly Color[] Palette = { Accent, Cyan, Green, Amber, Pink };

		public static VisualElement Box(params string[] classes)
		{
			var element = new VisualElement();
			foreach (string name in classes)
			{
				element.AddToClassList(name);
			}

			return element;
		}

		public static Label Text(string text, params string[] classes)
		{
			var label = new Label(text);
			foreach (string name in classes)
			{
				label.AddToClassList(name);
			}

			return label;
		}

		public static Button Button(string text, Action onClick, params string[] classes)
		{
			var button = new Button(onClick) { text = text };
			button.AddToClassList("btn");
			foreach (string name in classes)
			{
				button.AddToClassList(name);
			}

			return button;
		}

		public static VisualElement Card(string title, params string[] classes)
		{
			VisualElement card = Box("card");
			foreach (string name in classes)
			{
				card.AddToClassList(name);
			}

			if (!string.IsNullOrEmpty(title))
			{
				card.Add(Text(title, "card-title"));
			}

			return card;
		}

		public static Label Code(string code)
		{
			Label label = Text(code, "code");
			return label;
		}

		public static void SetTranslate(VisualElement element, float x, float y)
		{
			element.style.translate = new Translate(new Length(x), new Length(y));
		}

		public static void SetScale(VisualElement element, float scale)
		{
			element.style.scale = new Scale(new Vector2(scale, scale));
		}

		public static void SetRotation(VisualElement element, float degrees)
		{
			element.style.rotate = new Rotate(Angle.Degrees(degrees));
		}

		public static Texture2D Gradient(Color top, Color bottom, Color right)
		{
			const int size = 64;
			var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
			{
				wrapMode = TextureWrapMode.Clamp,
				filterMode = FilterMode.Bilinear,
				hideFlags = HideFlags.HideAndDontSave
			};

			for (int y = 0; y < size; y++)
			{
				for (int x = 0; x < size; x++)
				{
					float v = y / (size - 1f);
					float u = x / (size - 1f);
					Color vertical = Color.Lerp(bottom, top, v);
					texture.SetPixel(x, y, Color.Lerp(vertical, right, u * 0.35f));
				}
			}

			texture.Apply();
			return texture;
		}
	}
}
