#if UNITY_INCLUDE_TESTS
using System;
using NUnit.Framework;
using UnityEngine;

namespace RDTween.Tests
{
	public sealed class TweenBlockTwoTests
	{
		private GameObject _object;

		[SetUp]
		public void SetUp() => _object = new GameObject("block two");

		[TearDown]
		public void TearDown()
		{
			Tween.KillAll();
			UnityEngine.Object.DestroyImmediate(_object);
		}

		[Test]
		public void MaterialAndLightExtensionsWriteTheirProperties()
		{
			Material material = new Material(Shader.Find("Sprites/Default"));
			material.ColorTo(Color.red, 1f).Complete();
			Assert.That(material.color, Is.EqualTo(Color.red));
			material.FadeTo(0.5f, 1f).Complete();
			Assert.That(material.color.a, Is.EqualTo(0.5f).Within(0.001f));
			material.ColorTo("_Color", Color.blue, 1f).Complete();
			Assert.That(material.color, Is.EqualTo(Color.blue));
			Assert.Throws<ArgumentException>(() => material.FloatTo("_Missing", 1f, 1f));

			Light light = _object.AddComponent<Light>();
			light.IntensityTo(3f, 1f).Complete();
			Assert.That(light.intensity, Is.EqualTo(3f).Within(0.001f));
			UnityEngine.Object.DestroyImmediate(material);
		}

		[Test]
		public void AudioSourceVolumeAndPitch()
		{
			AudioSource source = _object.AddComponent<AudioSource>();
			source.VolumeTo(0.25f, 1f).Complete();
			source.PitchTo(2f, 1f).Complete();

			Assert.That(source.volume, Is.EqualTo(0.25f).Within(0.001f));
			Assert.That(source.pitch, Is.EqualTo(2f).Within(0.001f));
		}

		[Test]
		public void RigidbodyMovesThroughPhysics()
		{
			Rigidbody body = _object.AddComponent<Rigidbody>();
			body.isKinematic = true;
			Rigidbody2D flat = new GameObject("flat").AddComponent<Rigidbody2D>();
			flat.bodyType = RigidbodyType2D.Kinematic;
			SimulationMode mode = Physics.simulationMode;
			SimulationMode2D mode2D = Physics2D.simulationMode;
			Physics.simulationMode = SimulationMode.Script;
			Physics2D.simulationMode = SimulationMode2D.Script;
			try
			{
				body.MoveTo(Vector3.one, 1f).Complete();
				flat.MoveTo(Vector2.one, 1f).Complete();
				Physics.Simulate(0.02f);
				Physics2D.Simulate(0.02f);

				Assert.That(Vector3.Distance(body.position, Vector3.one), Is.LessThan(0.001f));
				Assert.That(Vector2.Distance(flat.position, Vector2.one), Is.LessThan(0.001f));
			}
			finally
			{
				Physics.simulationMode = mode;
				Physics2D.simulationMode = mode2D;
				UnityEngine.Object.DestroyImmediate(flat.gameObject);
			}
		}
	}
}
#endif
