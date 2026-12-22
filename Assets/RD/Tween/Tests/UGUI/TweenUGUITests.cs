#if UNITY_INCLUDE_TESTS
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RDTween.Tests
{
	public sealed class TweenUGUITests
	{
		private GameObject _object;

		[SetUp]
		public void SetUp() => _object = new GameObject("ui", typeof(RectTransform));

		[TearDown]
		public void TearDown()
		{
			Tween.KillAll();
			Object.DestroyImmediate(_object);
		}

		[Test]
		public void SliderAndCounterReachTheirEndValues()
		{
			Slider slider = _object.AddComponent<Slider>();
			slider.ValueTo(0.75f, 1f).Complete();
			Assert.That(slider.value, Is.EqualTo(0.75f).Within(0.001f));

			TextMeshProUGUI text = new GameObject("text", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
			text.transform.SetParent(_object.transform);
			PropertyTween<int> count = text.CountTo(10, 20, 1f, "Score: {0}").SetEase(EaseType.Linear);
			count.Goto(0.5f);
			Assert.That(text.text, Is.EqualTo("Score: 15"));
		}

		[Test]
		public void TypewriterRevealsCharactersAndLeavesTheTextUncut()
		{
			if (Resources.Load<TMP_Settings>("TMP Settings") == null)
			{
				Assert.Ignore("TMP Essential Resources are not imported.");
			}

			_object.AddComponent<Canvas>();
			TextMeshProUGUI text = new GameObject("label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
			text.transform.SetParent(_object.transform);
			text.text = "abcd";

			PropertyTween<float> tween = text.TypewriterTo(1f);
			Assert.That(text.maxVisibleCharacters, Is.Zero);

			tween.Goto(0.5f);
			Assert.That(text.maxVisibleCharacters, Is.EqualTo(2));
			tween.Complete();
			Assert.That(text.maxVisibleCharacters, Is.GreaterThanOrEqualTo(4));
		}
	}
}
#endif
