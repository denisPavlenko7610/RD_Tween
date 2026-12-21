using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using TweenApi = RD.Tween.Tween;

namespace RD.Tween.Examples
{
	/// <summary>Transform shortcuts and effects on real 3D objects, each station labelled with the code that drives it.</summary>
	internal sealed class TransformPage : ShowcasePage
	{
		private readonly List<Station> _stations = new();
		private readonly List<GameObject> _objects = new();
		private VisualElement _labels;
		private float _spin;

		public TransformPage(ShowcaseContext context) : base(context)
		{
		}

		public override string Title => "Transforms & effects";

		public override string Subtitle => "Move, rotate, scale, color, jump, punch and shake with one line each.";

		public override string Snippet => "cube.LocalJumpTo(target, 0.7f, height: 0.9f);";

		public override bool UsesWorld => true;

		protected override void Construct(VisualElement root)
		{
			root.AddToClassList("page--world");
			_labels = ShowcaseUI.Box("world-labels");
			_labels.pickingMode = PickingMode.Ignore;
			root.Add(_labels);
		}

		public override void Enter()
		{
			const float dx = 3.8f;
			const float top = 1.7f;
			const float bottom = -2.15f;

			Station move = AddStation("MoveTo", "cube.LocalMoveTo(up, 0.8f)\n  .SetLoops(-1, Yoyo)", new Vector3(-dx, top, 0f));
			Station rotate = AddStation("Tween.To (any value)", "Tween.To(this, get, set, 360f, 2.4f)\n  .SetEase(Linear).SetLoops(-1)", new Vector3(0f, top, 0f));
			Station scale = AddStation("ScaleTo + Color", "sphere.ScaleTo(big, 0.9f)\n  .SetEase(OutElastic)", new Vector3(dx, top, 0f));
			Station jump = AddStation("JumpTo", "cube.LocalJumpTo(b, 0.7f, 0.9f)", new Vector3(-dx, bottom, 0f));
			Station punch = AddStation("PunchScale", "cube.PunchScale(Vector3.one * 0.6f, 0.5f)", new Vector3(0f, bottom, 0f));
			Station shake = AddStation("ShakePosition", "cube.ShakeLocalPosition(strength, 0.6f)", new Vector3(dx, bottom, 0f));

			Transform moveCube = Spawn(PrimitiveType.Cube, move.Anchor + Vector3.down * 0.6f, ShowcaseUI.Cyan, 0.9f);
			moveCube.LocalMoveTo(move.Anchor + Vector3.up * 0.6f, 0.8f)
				.SetEase(EaseType.InOutSine)
				.SetLoops(-1, TweenLoopType.Yoyo);

			Transform rotateCube = Spawn(PrimitiveType.Cube, rotate.Anchor, ShowcaseUI.Accent, 1.1f);
			TweenApi.To(
					this,
					() => _spin,
					value =>
					{
						_spin = value;
						rotateCube.localRotation = Quaternion.Euler(25f, value, value * 0.5f);
					},
					360f,
					2.4f
				)
				.From(0f)
				.SetEase(EaseType.Linear)
				.SetLoops(-1);

			Transform sphere = Spawn(PrimitiveType.Sphere, scale.Anchor, ShowcaseUI.Green, 0.8f);
			sphere.ScaleTo(Vector3.one * 1.45f, 0.9f)
				.SetEase(EaseType.OutElastic)
				.SetLoops(-1, TweenLoopType.Yoyo);
			Material material = sphere.GetComponent<Renderer>().material;
			TweenApi.To(sphere, () => material.color, value => material.color = value, ShowcaseUI.Pink, 0.9f)
				.SetEase(EaseType.InOutSine)
				.SetLoops(-1, TweenLoopType.Yoyo);

			Vector3 jumpA = jump.Anchor + Vector3.left * 1.1f;
			Vector3 jumpB = jump.Anchor + Vector3.right * 1.1f;
			Transform jumper = Spawn(PrimitiveType.Cube, jumpA, ShowcaseUI.Amber, 0.7f);
			TweenApi.Sequence()
				.Append(jumper.LocalJumpTo(jumpB, 0.7f, 0.9f, autoPlay: false))
				.AppendInterval(0.15f)
				.Append(jumper.LocalJumpTo(jumpA, 0.7f, 0.9f, autoPlay: false))
				.AppendInterval(0.15f)
				.SetTarget(this)
				.SetLoops(-1)
				.Play();

			Transform puncher = Spawn(PrimitiveType.Cube, punch.Anchor, ShowcaseUI.Pink, 1f);
			TweenApi.Sequence()
				.Append(puncher.PunchScale(Vector3.one * 0.6f, 0.5f, autoPlay: false))
				.AppendInterval(0.8f)
				.SetTarget(this)
				.SetLoops(-1)
				.Play();

			Transform shaker = Spawn(PrimitiveType.Cube, shake.Anchor, ShowcaseUI.Cyan, 1f);
			TweenApi.Sequence()
				.Append(shaker.ShakeLocalPosition(new Vector3(0.35f, 0.35f, 0f), 0.6f, autoPlay: false))
				.AppendInterval(0.8f)
				.SetTarget(this)
				.SetLoops(-1)
				.Play();
		}

		public override void Tick()
		{
			foreach (Station station in _stations)
			{
				Vector3 world = Context.WorldRoot.TransformPoint(station.Anchor + Vector3.down * 1.15f);
				if (!Context.TryWorldToPanel(world, out Vector2 panel))
				{
					continue;
				}

				Vector2 local = _labels.WorldToLocal(panel);
				station.Label.style.left = local.x;
				station.Label.style.top = local.y;
			}
		}

		public override void Exit()
		{
			base.Exit();
			foreach (GameObject go in _objects)
			{
				if (go != null)
				{
					TweenApi.Kill(go.transform);
					Object.Destroy(go);
				}
			}

			_objects.Clear();
			_stations.Clear();
			_labels.Clear();
		}

		private Station AddStation(string title, string code, Vector3 anchor)
		{
			VisualElement label = ShowcaseUI.Box("world-label");
			label.Add(ShowcaseUI.Text(title, "world-label-title"));
			label.Add(ShowcaseUI.Text(code, "world-label-code"));
			_labels.Add(label);

			var station = new Station(anchor, label);
			_stations.Add(station);
			return station;
		}

		private Transform Spawn(PrimitiveType type, Vector3 position, Color color, float scale)
		{
			GameObject go = CreatePrimitive(type, type.ToString(), position, color, scale);
			_objects.Add(go);
			return go.transform;
		}

		private sealed class Station
		{
			public Station(Vector3 anchor, VisualElement label)
			{
				Anchor = anchor;
				Label = label;
			}

			public Vector3 Anchor { get; }

			public VisualElement Label { get; }
		}
	}
}
