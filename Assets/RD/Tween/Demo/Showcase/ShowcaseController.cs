using System;
using System.Collections.Generic;
using RD.Tween.Internal;
using UnityEngine;
using UnityEngine.UIElements;
using TweenApi = RD.Tween.Tween;

namespace RD.Tween.Examples
{
	/// <summary>
	/// Entry point of the RD Tween showcase scene. Builds a tabbed UI Toolkit shell in code, owns the pages and runs an
	/// optional auto tour that cycles through them (useful for recording store videos).
	/// </summary>
	[RequireComponent(typeof(UIDocument))]
	public sealed class ShowcaseController : MonoBehaviour
	{
		[SerializeField] private UIDocument _document;
		[SerializeField] private StyleSheet _styleSheet;
		[SerializeField] private Camera _camera;
		[SerializeField] private Transform _worldRoot;
		[SerializeField] private bool _autoTour;
		[SerializeField, Min(3f)] private float _tourInterval = 9f;

		private readonly List<ShowcasePage> _pages = new();
		private readonly List<Button> _navButtons = new();
		private ShowcaseContext _context;
		private VisualElement _boundRoot;
		private VisualElement _main;
		private VisualElement _content;
		private Label _title;
		private Label _subtitle;
		private Label _snippet;
		private Label _footer;
		private Toggle _tourToggle;
		private Texture2D _sidebarTexture;
		private int _current = -1;
		private float _nextTour;
		private float _nextFooter;
		private float _smoothedDelta = 1f / 60f;

		private void Awake()
		{
			_document ??= GetComponent<UIDocument>();
			_camera ??= Camera.main;
			if (_worldRoot == null)
			{
				_worldRoot = new GameObject("World").transform;
				_worldRoot.SetParent(transform, false);
			}
		}

		private void Update()
		{
			VisualElement root = _document != null && _document.isActiveAndEnabled ? _document.rootVisualElement : null;
			if (root?.panel == null)
			{
				Release();
				return;
			}

			if (!ReferenceEquals(root, _boundRoot))
			{
				Release();
				try
				{
					Bind(root);
				}
				catch (Exception exception)
				{
					enabled = false;
					UnityLogger.LogException(exception, this);
					return;
				}
			}

			_smoothedDelta = Mathf.Lerp(_smoothedDelta, Time.unscaledDeltaTime, 0.05f);
			if (_current >= 0)
			{
				_pages[_current].Tick();
			}

			if (_autoTour && Time.unscaledTime >= _nextTour)
			{
				Show((_current + 1) % _pages.Count);
			}

			if (Time.unscaledTime >= _nextFooter)
			{
				_nextFooter = Time.unscaledTime + 0.5f;
				_footer.text = ShowcaseUI.HideStats
					? string.Empty
					: $"{TweenApi.ActiveCount():N0} top-level tweens\n{1f / _smoothedDelta:0} FPS";
			}
		}

		private void OnDisable() => Release();

		private void OnDestroy()
		{
			Release();
			if (_sidebarTexture != null)
			{
				Destroy(_sidebarTexture);
			}
		}

		private void Bind(VisualElement root)
		{
			_boundRoot = root;
			if (_styleSheet != null)
			{
				root.styleSheets.Add(_styleSheet);
			}
			else
			{
				UnityLogger.LogWarning("ShowcaseController has no style sheet assigned; the showcase will look unstyled.", this);
			}

			_context = new ShowcaseContext(this, _camera, _worldRoot) { Panel = root.panel };
			if (_camera != null)
			{
				_camera.clearFlags = CameraClearFlags.SolidColor;
				_camera.backgroundColor = ShowcaseUI.Background;
			}

			_pages.Add(new EasingsPage(_context));
			_pages.Add(new UiMotionPage(_context));
			_pages.Add(new TransformPage(_context));
			_pages.Add(new SequencePage(_context));
			_pages.Add(new AsyncPage(_context));
			_pages.Add(new StressPage(_context));

			VisualElement app = ShowcaseUI.Box("app");
			app.Add(BuildSidebar());

			_main = ShowcaseUI.Box("main");
			VisualElement header = ShowcaseUI.Box("header");
			_title = ShowcaseUI.Text(string.Empty, "page-title");
			_subtitle = ShowcaseUI.Text(string.Empty, "page-subtitle");
			_snippet = ShowcaseUI.Text(string.Empty, "snippet");
			header.Add(_title);
			header.Add(_subtitle);
			header.Add(_snippet);
			_main.Add(header);

			_content = ShowcaseUI.Box("content");
			_main.Add(_content);
			app.Add(_main);
			root.Add(app);

			foreach (ShowcasePage page in _pages)
			{
				page.Build();
				page.Root.style.display = DisplayStyle.None;
				_content.Add(page.Root);
			}

			Show(0);
		}

		private VisualElement BuildSidebar()
		{
			VisualElement sidebar = ShowcaseUI.Box("sidebar");
			_sidebarTexture = ShowcaseUI.Gradient(
				new Color(0.12f, 0.2f, 0.45f),
				new Color(0.24f, 0.13f, 0.5f),
				new Color(0.3f, 0.16f, 0.6f)
			);
			sidebar.style.backgroundImage = new StyleBackground(_sidebarTexture);

			VisualElement brand = ShowcaseUI.Box("brand");
			brand.Add(ShowcaseUI.Text("RD", "brand-badge"));
			VisualElement names = ShowcaseUI.Box("brand-names");
			names.Add(ShowcaseUI.Text("RD Tween", "brand-title"));
			names.Add(ShowcaseUI.Text("Tweening for Unity 6", "brand-version"));
			brand.Add(names);
			sidebar.Add(brand);

			VisualElement nav = ShowcaseUI.Box("nav");
			for (int i = 0; i < _pages.Count; i++)
			{
				int index = i;
				Button button = ShowcaseUI.Button($"{i + 1:00}   {_pages[i].Title}", () => SelectFromUser(index), "nav-item");
				_navButtons.Add(button);
				nav.Add(button);
			}

			sidebar.Add(nav);

			VisualElement footer = ShowcaseUI.Box("sidebar-footer");
			_tourToggle = new Toggle("Auto tour") { value = _autoTour };
			_tourToggle.AddToClassList("toggle");
			_tourToggle.RegisterValueChangedCallback(evt =>
			{
				_autoTour = evt.newValue;
				_nextTour = Time.unscaledTime + _tourInterval;
			});
			footer.Add(_tourToggle);
			_footer = ShowcaseUI.Text(string.Empty, "footer-stats");
			footer.Add(_footer);
			sidebar.Add(footer);
			return sidebar;
		}

		/// <summary>Number of tabs, available once the UI is bound.</summary>
		public int PageCount => _pages.Count;

		/// <summary>Switches to the tab at <paramref name="index"/>.</summary>
		public void ShowPage(int index)
		{
			if (index < 0 || index >= _pages.Count)
			{
				throw new ArgumentOutOfRangeException(nameof(index));
			}

			Show(index);
		}

		private void SelectFromUser(int index)
		{
			Show(index);
		}

		private void Show(int index)
		{
			if (_current == index)
			{
				return;
			}

			if (_current >= 0)
			{
				ShowcasePage previous = _pages[_current];
				previous.Exit();
				previous.Root.style.display = DisplayStyle.None;
				_navButtons[_current].RemoveFromClassList("nav-item--active");
			}

			_current = index;
			ShowcasePage page = _pages[index];
			page.Root.style.display = DisplayStyle.Flex;
			_navButtons[index].AddToClassList("nav-item--active");
			_main.EnableInClassList("main--world", page.UsesWorld);
			_title.text = page.Title;
			_subtitle.text = page.Subtitle;
			_snippet.text = page.Snippet;
			_nextTour = Time.unscaledTime + _tourInterval;

			page.Enter();
		}

		private void Release()
		{
			if (_boundRoot == null)
			{
				return;
			}

			if (_current >= 0)
			{
				_pages[_current].Exit();
			}

			foreach (ShowcasePage page in _pages)
			{
				page.Dispose();
			}

			_pages.Clear();
			_navButtons.Clear();
			_boundRoot.Clear();
			if (_styleSheet != null)
			{
				_boundRoot.styleSheets.Remove(_styleSheet);
			}

			_boundRoot = null;
			_current = -1;
		}
	}
}
