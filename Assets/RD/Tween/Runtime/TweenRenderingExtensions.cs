using System;
using UnityEngine;

namespace RDTween
{
	public static class TweenRenderingExtensions
	{
		// Animates the material you pass: renderer.material is a per-renderer copy, sharedMaterial changes the asset.
		public static PropertyTween<Color> ColorTo(this Material material, Color target, float duration)
		{
			TweenArguments.Require(material);

			return TweenManager.Default.To(
				material,
				static state => ((Material)state).color,
				static (state, value) => ((Material)state).color = value,
				target,
				duration,
				TweenValues.Color
			);
		}

		public static PropertyTween<float> FadeTo(this Material material, float target, float duration)
		{
			TweenArguments.Require(material);

			return TweenManager.Default.To(
				material,
				static state => ((Material)state).color.a,
				static (state, value) =>
				{
					Material m = (Material)state;
					Color color = m.color;
					color.a = value;
					m.color = color;
				},
				target,
				duration,
				TweenValues.Float
			);
		}

		public static PropertyTween<Color> ColorTo(this Material material, string property, Color target, float duration)
		{
			MaterialProperty state = new MaterialProperty(material, property);
			PropertyTween<Color> tween = TweenManager.Default.To(
				state,
				static s => ((MaterialProperty)s).Material.GetColor(((MaterialProperty)s).Id),
				static (s, value) => ((MaterialProperty)s).Material.SetColor(((MaterialProperty)s).Id, value),
				target,
				duration,
				TweenValues.Color
			);
			tween.Own(material);
			return tween;
		}

		public static PropertyTween<float> FloatTo(this Material material, string property, float target, float duration)
		{
			MaterialProperty state = new MaterialProperty(material, property);
			PropertyTween<float> tween = TweenManager.Default.To(
				state,
				static s => ((MaterialProperty)s).Material.GetFloat(((MaterialProperty)s).Id),
				static (s, value) => ((MaterialProperty)s).Material.SetFloat(((MaterialProperty)s).Id, value),
				target,
				duration,
				TweenValues.Float
			);
			tween.Own(material);
			return tween;
		}

		public static PropertyTween<Color> ColorTo(this Light light, Color target, float duration)
		{
			TweenArguments.Require(light);

			return TweenManager.Default.To(
				light,
				static state => ((Light)state).color,
				static (state, value) => ((Light)state).color = value,
				target,
				duration,
				TweenValues.Color
			);
		}

		public static PropertyTween<float> IntensityTo(this Light light, float target, float duration)
		{
			TweenArguments.Require(light);

			return TweenManager.Default.To(
				light,
				static state => ((Light)state).intensity,
				static (state, value) => ((Light)state).intensity = value,
				target,
				duration,
				TweenValues.Float
			);
		}

		private sealed class MaterialProperty
		{
			public readonly Material Material;
			public readonly int Id;

			public MaterialProperty(Material material, string property)
			{
				TweenArguments.Require(material);
				Id = Shader.PropertyToID(property);
				if (!material.HasProperty(Id))
				{
					throw new ArgumentException($"Material '{material.name}' has no property '{property}'.", nameof(property));
				}

				Material = material;
			}
		}
	}
}
