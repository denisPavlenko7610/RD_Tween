using UnityEditor;

namespace RDTween.Editor
{
	// Shows only the fields the chosen animation uses.
	[CustomEditor(typeof(TweenAnimation)), CanEditMultipleObjects]
	internal sealed class TweenAnimationEditor : UnityEditor.Editor
	{
		public override void OnInspectorGUI()
		{
			serializedObject.Update();

			SerializedProperty kindProperty = Field("kind");
			TweenAnimationKind kind = (TweenAnimationKind)kindProperty.intValue;
			bool mixed = kindProperty.hasMultipleDifferentValues;
			bool effect = kind is TweenAnimationKind.PunchScale or TweenAnimationKind.ShakePosition;

			if (!mixed)
			{
				switch (kind)
				{
					case TweenAnimationKind.Fade:
						Field("alpha");
						break;
					case TweenAnimationKind.Color:
						Field("color");
						break;
					case TweenAnimationKind.Path:
						DrawPathFields();
						break;
					default:
						Field("vector", kind == TweenAnimationKind.LocalRotate ? "Angles" : effect ? "Strength" : "Value");
						break;
				}

				if (effect)
				{
					Field("vibrato");
				}
				else
				{
					Field("relative");
					if (kind != TweenAnimationKind.Path)
					{
						Field("from");
					}
				}
			}

			EditorGUILayout.Space();
			Field("duration");
			Field("delay");
			if (!effect)
			{
				if (!Field("useCurve").boolValue)
				{
					Field("ease");
				}
				else
				{
					Field("curve");
				}
			}

			if (Field("loops").intValue != 1)
			{
				Field("loopType");
			}

			Field("unscaledTime");
			Field("playOnEnable");
			Field("onComplete");

			// An edited value restarts a running preview, so the change is seen at once.
			if (serializedObject.ApplyModifiedProperties() && TweenPreview.IsRunning)
			{
				StartPreview();
			}

			EditorGUILayout.Space();
			using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
			{
				if (UnityEngine.GUILayout.Button(TweenPreview.IsRunning ? "Stop Preview" : "Preview"))
				{
					if (TweenPreview.IsRunning)
					{
						TweenPreview.Stop();
					}
					else
					{
						StartPreview();
					}
				}
			}
		}

		private void OnDisable() => TweenPreview.Stop();

		private void DrawPathFields()
		{
			SerializedProperty points = serializedObject.FindProperty("waypoints");
			EditorGUILayout.PropertyField(points);
			Field("smooth");
			if (targets.Length == 1 && UnityEngine.GUILayout.Button("Add Point"))
			{
				TweenAnimation animation = (TweenAnimation)target;
				int count = points.arraySize;
				// Next to the previous point, or to the object for the first one.
				UnityEngine.Vector3 previous = count > 0 ? points.GetArrayElementAtIndex(count - 1).vector3Value
					: animation.relative ? UnityEngine.Vector3.zero : animation.transform.localPosition;
				points.arraySize = count + 1;
				points.GetArrayElementAtIndex(count).vector3Value = previous + UnityEngine.Vector3.right;
			}
		}

		// Draws the path and a move handle for every waypoint.
		private void OnSceneGUI()
		{
			TweenAnimation animation = (TweenAnimation)target;
			if (animation.kind != TweenAnimationKind.Path || animation.waypoints.Length == 0
				|| TweenPreview.IsRunning || EditorApplication.isPlaying)
			{
				return;
			}

			UnityEngine.Transform transform = animation.transform;
			UnityEngine.Matrix4x4 world = transform.parent != null ? transform.parent.localToWorldMatrix : UnityEngine.Matrix4x4.identity;
			UnityEngine.Vector3 offset = animation.relative ? transform.localPosition : UnityEngine.Vector3.zero;
			DrawCurve(animation, world);

			for (int index = 0; index < animation.waypoints.Length; index++)
			{
				UnityEngine.Vector3 position = world.MultiplyPoint3x4(animation.waypoints[index] + offset);
				Handles.Label(position, $"  {index + 1}");
				EditorGUI.BeginChangeCheck();
				UnityEngine.Vector3 moved = Handles.PositionHandle(position, UnityEngine.Quaternion.identity);
				if (EditorGUI.EndChangeCheck())
				{
					Undo.RecordObject(animation, "Move Path Point");
					animation.waypoints[index] = world.inverse.MultiplyPoint3x4(moved) - offset;
					PrefabUtility.RecordPrefabInstancePropertyModifications(animation);
				}
			}
		}

		private static void DrawCurve(TweenAnimation animation, UnityEngine.Matrix4x4 world)
		{
			const int StepsPerSegment = 20;
			UnityEngine.Vector3[] tail = animation.PathPoints();
			UnityEngine.Vector3[] points = new UnityEngine.Vector3[tail.Length + 1];
			points[0] = animation.transform.localPosition;
			tail.CopyTo(points, 1);

			UnityEngine.Vector3[] line = new UnityEngine.Vector3[tail.Length * StepsPerSegment + 1];
			for (int step = 0; step < line.Length; step++)
			{
				line[step] = world.MultiplyPoint3x4(
					TweenPathExtensions.Sample(points, step / (float)StepsPerSegment, animation.smooth));
			}

			Handles.DrawAAPolyLine(3f, line);
		}

		private void StartPreview()
		{
			TweenPreview.Stop();
			foreach (UnityEngine.Object item in targets)
			{
				TweenPreview.Add((TweenAnimation)item);
			}
		}

		private SerializedProperty Field(string name, string label = null)
		{
			SerializedProperty property = serializedObject.FindProperty(name);
			if (label == null)
			{
				EditorGUILayout.PropertyField(property);
			}
			else
			{
				EditorGUILayout.PropertyField(property, new UnityEngine.GUIContent(label));
			}

			return property;
		}
	}
}
