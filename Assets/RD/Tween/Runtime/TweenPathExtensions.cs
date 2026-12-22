using System;
using UnityEngine;

namespace RDTween
{
	public static class TweenPathExtensions
	{
		// Moves from the current position through the waypoints at an even pace.
		// Smooth draws a Catmull-Rom curve, otherwise straight segments. The array is copied.
		public static PropertyTween<float> PathTo(this Transform transform, Vector3[] waypoints, float duration, bool smooth = true) =>
			Create(new PathState(transform, waypoints, smooth, local: false), duration);

		public static PropertyTween<float> LocalPathTo(this Transform transform, Vector3[] waypoints, float duration, bool smooth = true) =>
			Create(new PathState(transform, waypoints, smooth, local: true), duration);

		// Position in segments: 1.5 is halfway between the second and third points. Also draws the scene gizmo.
		internal static Vector3 Sample(Vector3[] points, float position, bool smooth)
		{
			int last = points.Length - 1;
			int from = Mathf.Clamp((int)position, 0, last - 1);
			float t = position - from;
			Vector3 a = points[from];
			Vector3 b = points[from + 1];
			if (!smooth)
			{
				return Vector3.LerpUnclamped(a, b, t);
			}

			Vector3 before = points[Mathf.Max(from - 1, 0)];
			Vector3 after = points[Mathf.Min(from + 2, last)];
			return 0.5f * (2f * a
				+ (b - before) * t
				+ (2f * before - 5f * a + 4f * b - after) * (t * t)
				+ (3f * a - before - 3f * b + after) * (t * t * t));
		}

		private static PropertyTween<float> Create(PathState path, float duration)
		{
			PropertyTween<float> tween = TweenManager.Default.To(
				path,
				static state =>
				{
					((PathState)state).Build();
					return 0f;
				},
				static (state, value) => ((PathState)state).Apply(value),
				1f,
				duration,
				TweenValues.Float
			);
			tween.Own(path.Transform);
			tween.Length = () =>
			{
				path.Build();
				return path.Total;
			};
			return tween;
		}

		private sealed class PathState
		{
			private const int StepsPerSegment = 20;

			public readonly Transform Transform;
			private readonly Vector3[] _points;
			private readonly float[] _lengths;
			private readonly bool _smooth;
			private readonly bool _local;

			public PathState(Transform transform, Vector3[] waypoints, bool smooth, bool local)
			{
				TweenArguments.Require(transform);
				if (waypoints == null || waypoints.Length == 0)
				{
					throw new ArgumentException("A path needs at least one waypoint.", nameof(waypoints));
				}

				// The first point is the start, filled in when the tween begins.
				_points = new Vector3[waypoints.Length + 1];
				for (int index = 0; index < waypoints.Length; index++)
				{
					_points[index + 1] = TweenArguments.Finite(waypoints[index], nameof(waypoints));
				}

				_lengths = new float[waypoints.Length * StepsPerSegment + 1];
				Transform = transform;
				_smooth = smooth;
				_local = local;
			}

			public float Total => _lengths[^1];

			public void Build()
			{
				_points[0] = _local ? Transform.localPosition : Transform.position;
				Vector3 previous = _points[0];
				for (int step = 1; step < _lengths.Length; step++)
				{
					Vector3 point = Point(step / (float)StepsPerSegment);
					_lengths[step] = _lengths[step - 1] + Vector3.Distance(previous, point);
					previous = point;
				}
			}

			// Share is the travelled part of the length; overshooting eases are clamped to the path.
			public void Apply(float share)
			{
				float distance = Mathf.Clamp01(share) * Total;
				int step = Array.BinarySearch(_lengths, distance);
				if (step < 0)
				{
					step = Mathf.Clamp(~step, 1, _lengths.Length - 1);
				}

				float position = 0f;
				if (step > 0)
				{
					float segment = _lengths[step] - _lengths[step - 1];
					float part = segment > 0f ? (distance - _lengths[step - 1]) / segment : 1f;
					position = (step - 1 + part) / StepsPerSegment;
				}

				Vector3 value = share >= 1f ? _points[^1] : Point(position);
				if (_local)
				{
					Transform.localPosition = value;
				}
				else
				{
					Transform.position = value;
				}
			}

			private Vector3 Point(float position) => Sample(_points, position, _smooth);
		}
	}
}
