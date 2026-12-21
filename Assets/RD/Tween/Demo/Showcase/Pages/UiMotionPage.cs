using UnityEngine;
using UnityEngine.UIElements;
using TweenApi = RD.Tween.Tween;

namespace RD.Tween.Examples
{
	/// <summary>Typical game UI motion: a reward popup, staggered items, a coin counter, a progress bar and a toast.</summary>
	internal sealed class UiMotionPage : ShowcasePage
	{
		private const int ItemCount = 3;
		private const float AutoInterval = 4.6f;

		private readonly VisualElement[] _items = new VisualElement[ItemCount];
		private readonly float[] _itemScale = new float[ItemCount];

		private VisualElement _phone;
		private VisualElement _overlay;
		private VisualElement _popup;
		private VisualElement _coinIcon;
		private VisualElement _xpFill;
		private VisualElement _toast;
		private VisualElement _claim;
		private VisualElement _chest;
		private float _bob;
		private Label _coins;
		private Label _level;

		private float _overlayAlpha;
		private float _popupScale;
		private float _coinValue = 1250f;
		private int _shownCoins = -1;
		private float _xp = 0.35f;
		private int _levelValue = 7;
		private float _toastOffset = 1f;
		private float _shake;
		private float _press = 1f;
		private float _coinPulse;
		private float _levelPulse;
		private float _nextAuto;
		private TweenCore _reward;

		public UiMotionPage(ShowcaseContext context) : base(context)
		{
		}

		public override string Title => "UI motion";

		public override string Subtitle => "Popups, staggered items, counters, bars and toasts built from a few sequences.";

		public override string Snippet => "Tween.Sequence().Append(show).Insert(0.25f, item).Append(count).Play();";

		protected override void Construct(VisualElement root)
		{
			root.AddToClassList("page--row");

			_phone = ShowcaseUI.Box("phone");
			VisualElement screen = ShowcaseUI.Box("phone-screen");
			_phone.Add(screen);

			VisualElement hud = ShowcaseUI.Box("hud");
			VisualElement coinChip = ShowcaseUI.Box("chip");
			_coinIcon = ShowcaseUI.Box("coin");
			_coins = ShowcaseUI.Text("0", "chip-text");
			coinChip.Add(_coinIcon);
			coinChip.Add(_coins);
			hud.Add(coinChip);

			VisualElement levelChip = ShowcaseUI.Box("chip", "chip--level");
			_level = ShowcaseUI.Text(string.Empty, "chip-text");
			levelChip.Add(_level);
			VisualElement xpTrack = ShowcaseUI.Box("xp-track");
			_xpFill = ShowcaseUI.Box("xp-fill");
			xpTrack.Add(_xpFill);
			levelChip.Add(xpTrack);
			hud.Add(levelChip);
			screen.Add(hud);

			VisualElement hero = ShowcaseUI.Box("hero");
			hero.Add(ShowcaseUI.Text("DAILY CHEST", "hero-title"));
			_chest = ShowcaseUI.Box("chest");
			hero.Add(_chest);
			screen.Add(hero);

			_claim = ShowcaseUI.Button("CLAIM REWARD", PlayReward, "btn--primary", "claim");
			screen.Add(_claim);

			_overlay = ShowcaseUI.Box("overlay");
			_overlay.pickingMode = PickingMode.Ignore;
			_popup = ShowcaseUI.Box("popup");
			_popup.Add(ShowcaseUI.Text("REWARD!", "popup-title"));
			VisualElement items = ShowcaseUI.Box("popup-items");
			for (int i = 0; i < ItemCount; i++)
			{
				_items[i] = ShowcaseUI.Box("reward-item", "reward-item--" + i);
				items.Add(_items[i]);
			}

			_popup.Add(items);
			_popup.Add(ShowcaseUI.Text("+250 coins  ·  +35 XP", "popup-copy"));
			_overlay.Add(_popup);
			screen.Add(_overlay);

			_toast = ShowcaseUI.Box("toast");
			_toast.Add(ShowcaseUI.Text("Achievement unlocked: Speed Runner", "toast-text"));
			screen.Add(_toast);

			root.Add(_phone);

			VisualElement side = ShowcaseUI.Box("side-column");
			VisualElement controls = ShowcaseUI.Card("TRY IT");
			controls.Add(ShowcaseUI.Button("Play reward flow", PlayReward, "btn--primary"));
			controls.Add(ShowcaseUI.Button("Show toast", PlayToast));
			controls.Add(ShowcaseUI.Button("Shake screen", PlayShake));
			side.Add(controls);

			VisualElement code = ShowcaseUI.Card("REWARD FLOW");
			code.Add(
				ShowcaseUI.Code(
					"Tween.Sequence()\n" +
					"    .Append(popup.ScaleIn().SetEase(OutBack))\n" +
					"    .Insert(0.25f, item0.Pop())\n" +
					"    .Insert(0.35f, item1.Pop())\n" +
					"    .Insert(0.45f, item2.Pop())\n" +
					"    .AppendInterval(0.6f)\n" +
					"    .Append(popup.ScaleOut().SetEase(InBack))\n" +
					"    .Append(coins.CountTo(1500))\n" +
					"    .Join(xpBar.FillTo(0.7f))\n" +
					"    .Play();"
				)
			);
			side.Add(code);
			root.Add(side);
		}

		public override void Enter()
		{
			ResetVisuals();
			_nextAuto = Time.unscaledTime + 0.6f;
			Float(() => _bob, SetBob, 1f, 1.1f).SetEase(EaseType.InOutSine).SetLoops(-1, TweenLoopType.Yoyo).Play();
		}

		public override void Tick()
		{
			if (Time.unscaledTime >= _nextAuto)
			{
				_nextAuto = Time.unscaledTime + AutoInterval;
				PlayReward();
				TweenApi.DelayedCall(2.9f, PlayToast).SetTarget(this);
			}
		}

		private void SetBob(float value)
		{
			_bob = value;
			ShowcaseUI.SetTranslate(_chest, 0f, -12f * value);
		}

		private void ResetVisuals()
		{
			SetBob(0f);
			SetOverlay(0f);
			SetPopupScale(0f);
			for (int i = 0; i < ItemCount; i++)
			{
				SetItemScale(i, 0f);
			}

			SetCoins(_coinValue);
			SetXp(_xp);
			SetToast(1f);
			SetShake(0f);
			SetPress(1f);
			SetCoinPulse(0f);
			SetLevelPulse(0f);
		}

		private void PlayReward()
		{
			_reward?.Kill();
			_nextAuto = Time.unscaledTime + AutoInterval;
			PlayPress();

			float targetCoins = _coinValue + 250f;
			float targetXp = _xp + 0.35f;

			TweenSequence sequence = TweenApi.Sequence()
				.Append(Float(() => _overlayAlpha, SetOverlay, 1f, 0.25f).From(0f).SetEase(EaseType.OutQuad))
				.Join(Float(() => _popupScale, SetPopupScale, 1f, 0.45f).From(0.5f).SetEase(EaseType.OutBack));

			for (int i = 0; i < ItemCount; i++)
			{
				int index = i;
				sequence.Insert(
					0.25f + i * 0.12f,
					Float(() => _itemScale[index], value => SetItemScale(index, value), 1f, 0.35f)
						.From(0f)
						.SetEase(EaseType.OutBack)
				);
			}

			sequence
				.AppendInterval(0.7f)
				.Append(Float(() => _popupScale, SetPopupScale, 0f, 0.3f).SetEase(EaseType.InBack))
				.Join(Float(() => _overlayAlpha, SetOverlay, 0f, 0.3f))
				.Append(Float(() => _coinValue, SetCoins, targetCoins, 0.9f).SetEase(EaseType.OutCubic))
				.Join(Float(() => _coinPulse, SetCoinPulse, 1f, 0.15f).From(0f).SetEase(EaseType.OutQuad))
				.Join(Float(() => _xp, SetXp, targetXp, 0.8f).SetEase(EaseType.OutQuart));

			_reward = sequence
				.SetTarget(this)
				.OnComplete(OnRewardComplete)
				.Play();
		}

		private void OnRewardComplete()
		{
			Float(() => _coinPulse, SetCoinPulse, 0f, 0.25f, autoPlay: true).SetEase(EaseType.OutBounce);
			if (_xp < 1f)
			{
				return;
			}

			_levelValue++;
			Float(() => _xp, SetXp, _xp - 1f, 0.4f, autoPlay: true).SetEase(EaseType.InOutQuad);
			Float(() => _levelPulse, SetLevelPulse, 1f, 0.18f, autoPlay: true)
				.From(0f)
				.SetEase(EaseType.OutQuad)
				.SetLoops(2, TweenLoopType.Yoyo);
		}

		private void PlayToast()
		{
			TweenApi.Sequence()
				.Append(Float(() => _toastOffset, SetToast, 0f, 0.45f).From(1f).SetEase(EaseType.OutBack))
				.AppendInterval(1.4f)
				.Append(Float(() => _toastOffset, SetToast, 1f, 0.3f).SetEase(EaseType.InBack))
				.SetTarget(this)
				.Play();
		}

		private void PlayShake()
		{
			Float(() => _shake, SetShake, 1f, 0.55f, autoPlay: true).From(0f).OnComplete(() => SetShake(0f));
		}

		private void PlayPress()
		{
			Float(() => _press, SetPress, 0.9f, 0.08f, autoPlay: true)
				.From(1f)
				.SetEase(EaseType.OutQuad)
				.SetLoops(2, TweenLoopType.Yoyo);
		}

		private PropertyTween<float> Float(
			System.Func<float> getter,
			System.Action<float> setter,
			float end,
			float duration,
			bool autoPlay = false
		) => TweenApi.To(this, getter, setter, end, duration, autoPlay);

		private void SetOverlay(float value)
		{
			_overlayAlpha = value;
			_overlay.style.opacity = value;
			_overlay.style.display = value > 0.001f ? DisplayStyle.Flex : DisplayStyle.None;
		}

		private void SetPopupScale(float value)
		{
			_popupScale = value;
			ShowcaseUI.SetScale(_popup, value);
		}

		private void SetItemScale(int index, float value)
		{
			_itemScale[index] = value;
			ShowcaseUI.SetScale(_items[index], value);
			ShowcaseUI.SetRotation(_items[index], (1f - value) * -40f);
		}

		private void SetCoins(float value)
		{
			_coinValue = value;
			int rounded = Mathf.RoundToInt(value);
			if (rounded != _shownCoins)
			{
				_shownCoins = rounded;
				_coins.text = rounded.ToString("N0");
			}
		}

		private void SetXp(float value)
		{
			_xp = value;
			_xpFill.style.width = Length.Percent(Mathf.Clamp01(value) * 100f);
			_level.text = "LV " + _levelValue;
		}

		private void SetToast(float value)
		{
			_toastOffset = value;
			ShowcaseUI.SetTranslate(_toast, value * 460f, 0f);
		}

		private void SetShake(float value)
		{
			_shake = value;
			float decay = 1f - value;
			float x = Mathf.Sin(value * 55f) * 14f * decay;
			float y = Mathf.Cos(value * 43f) * 6f * decay;
			ShowcaseUI.SetTranslate(_phone, x, y);
		}

		private void SetPress(float value)
		{
			_press = value;
			ShowcaseUI.SetScale(_claim, value);
		}

		private void SetCoinPulse(float value)
		{
			_coinPulse = value;
			ShowcaseUI.SetScale(_coinIcon, 1f + value * 0.45f);
		}

		private void SetLevelPulse(float value)
		{
			_levelPulse = value;
			ShowcaseUI.SetScale(_level, 1f + value * 0.35f);
		}

		public override void Exit()
		{
			base.Exit();
			_reward = null;
			ResetVisuals();
		}
	}
}
