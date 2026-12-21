using System;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.UIElements;
using TweenApi = RD.Tween.Tween;
using Random = UnityEngine.Random;

namespace RD.Tween.Examples
{
	/// <summary>Thousands of independent Vector3 tweens drawn with GPU instancing, with live frame statistics.</summary>
	internal sealed class StressPage : ShowcasePage
	{
		private const int Buckets = 4;
		private const int Batch = 1023;
		private const float AreaWidth = 12f;
		private const float AreaHeight = 6.4f;

		private static readonly int[] Counts = { 1000, 5000, 10000, 25000 };

		private static readonly EaseType[] Eases =
		{
			EaseType.InOutSine, EaseType.OutBack, EaseType.OutBounce, EaseType.InOutCubic, EaseType.OutElastic
		};

		private readonly System.Collections.Generic.List<Matrix4x4[]>[] _chunks = new System.Collections.Generic.List<Matrix4x4[]>[Buckets];
		private readonly int[] _bucketCounts = new int[Buckets];
		private readonly Material[] _materials = new Material[Buckets];
		private Mesh _mesh;
		private Label _stats;
		private Label _countLabel;
		private ProfilerRecorder _gcRecorder;
		private int _count = 10000;
		private float _smoothedDelta = 1f / 60f;
		private float _nextStats;

		public StressPage(ShowcaseContext context) : base(context)
		{
		}

		public override string Title => "Stress test";

		public override string Subtitle => "Each cube is its own tween with its own ease and duration. No pooling tricks in user code.";

		public override string Snippet => "Tween.To(this, get, set, target, duration).SetEase(ease).SetLoops(-1, Yoyo);";

		public override bool UsesWorld => true;

		protected override void Construct(VisualElement root)
		{
			root.AddToClassList("page--world");

			VisualElement panel = ShowcaseUI.Card("TWEENS", "stress-card");
			VisualElement row = ShowcaseUI.Box("btn-row");
			foreach (int count in Counts)
			{
				int captured = count;
				row.Add(ShowcaseUI.Button(count.ToString("N0"), () => Spawn(captured), "btn--small"));
			}

			panel.Add(row);
			_countLabel = ShowcaseUI.Text(string.Empty, "stress-count");
			panel.Add(_countLabel);
			_stats = ShowcaseUI.Text(string.Empty, "state");
			panel.Add(_stats);
			root.Add(panel);
		}

		public override void Enter()
		{
			EnsureResources();
			_gcRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
			Spawn(_count);
		}

		public override void Tick()
		{
			_smoothedDelta = Mathf.Lerp(_smoothedDelta, Time.unscaledDeltaTime, 0.05f);
			Render();

			if (Time.unscaledTime < _nextStats)
			{
				return;
			}

			_nextStats = Time.unscaledTime + 0.25f;
			if (ShowcaseUI.HideStats)
			{
				_stats.text = string.Empty;
				return;
			}

			string text =
				$"Active tweens: {TweenApi.ActiveCount():N0}\n" +
				$"Frame: {_smoothedDelta * 1000f:0.0} ms  ({1f / _smoothedDelta:0} FPS)";
			if (_gcRecorder.Valid)
			{
				text += $"\nGC alloc this frame: {FormatBytes(_gcRecorder.LastValue)}";
			}

			_stats.text = text;
		}

		public override void Exit()
		{
			base.Exit();
			if (_gcRecorder.Valid)
			{
				_gcRecorder.Dispose();
			}

			Array.Clear(_bucketCounts, 0, Buckets);
		}

		public override void Dispose()
		{
			base.Dispose();
			foreach (Material material in _materials)
			{
				if (material != null)
				{
					UnityEngine.Object.Destroy(material);
				}
			}
		}

		private void EnsureResources()
		{
			if (_mesh != null)
			{
				return;
			}

			GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
			_mesh = cube.GetComponent<MeshFilter>().sharedMesh;
			Material source = cube.GetComponent<Renderer>().sharedMaterial;
			UnityEngine.Object.Destroy(cube);

			for (int i = 0; i < Buckets; i++)
			{
				_materials[i] = new Material(source) { enableInstancing = true, color = ShowcaseUI.Palette[i] };
			}

			for (int i = 0; i < Buckets; i++)
			{
				_chunks[i] = new System.Collections.Generic.List<Matrix4x4[]>();
			}
		}

		private void Spawn(int count)
		{
			TweenApi.Kill(this);
			_count = count;
			_countLabel.text = $"{count:N0} cubes  ·  {count:N0} tweens";

			int perBucket = (count + Buckets - 1) / Buckets;
			for (int b = 0; b < Buckets; b++)
			{
				while (_chunks[b].Count * Batch < perBucket)
				{
					_chunks[b].Add(new Matrix4x4[Batch]);
				}

				_bucketCounts[b] = 0;
			}

			int columns = Mathf.CeilToInt(Mathf.Sqrt(count * AreaWidth / AreaHeight));
			int rows = Mathf.CeilToInt(count / (float)columns);
			float spacing = Mathf.Min(AreaWidth / columns, AreaHeight / rows);
			Vector3 size = Vector3.one * spacing * 0.62f;
			Vector3 origin = Context.WorldRoot.position + new Vector3(-columns * spacing * 0.5f, -rows * spacing * 0.5f, 0f);
			var state = Random.state;
			Random.InitState(1234);

			for (int i = 0; i < count; i++)
			{
				int bucket = i % Buckets;
				int index = _bucketCounts[bucket]++;
				Matrix4x4[] target = _chunks[bucket][index / Batch];
				int slot = index % Batch;

				var start = new Vector3(origin.x + (i % columns) * spacing, origin.y + (i / columns) * spacing, 0f);
				Vector3 end = start + new Vector3(0f, spacing * Random.Range(1.5f, 4f), -Random.Range(0f, 1.5f));
				target[slot] = Matrix4x4.TRS(start, Quaternion.identity, size);

				Vector3 position = start;
				TweenApi.To(
						this,
						() => position,
						value =>
						{
							position = value;
							target[slot] = Matrix4x4.TRS(value, Quaternion.identity, size);
						},
						end,
						Random.Range(0.6f, 1.8f)
					)
					.SetEase(Eases[Random.Range(0, Eases.Length)])
					.SetLoops(-1, TweenLoopType.Yoyo)
					.SetDelay(Random.Range(0f, 0.8f));
			}

			Random.state = state;
		}

		private void Render()
		{
			if (_mesh == null)
			{
				return;
			}

			for (int b = 0; b < Buckets; b++)
			{
				var parameters = new RenderParams(_materials[b]);
				int total = _bucketCounts[b];
				for (int chunk = 0; chunk * Batch < total; chunk++)
				{
					int length = Math.Min(Batch, total - chunk * Batch);
					Graphics.RenderMeshInstanced(parameters, _mesh, 0, _chunks[b][chunk], length);
				}
			}
		}

		private static string FormatBytes(long bytes) => bytes < 1024 ? $"{bytes} B" : $"{bytes / 1024f:0.0} KB";
	}
}
