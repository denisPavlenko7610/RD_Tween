using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace RDTween.Editor
{
	// Plays Tween Animations in Edit Mode and puts the objects back afterwards.
	internal static class TweenPreview
	{
		// How long a finished preview stays on its last frame.
		private const float HoldSeconds = 0.5f;

		private static readonly List<(TweenCore Tween, Action Restore)> Running = new();
		private static double _lastTime;
		private static float _held;

		public static bool IsRunning => Running.Count > 0;

		[InitializeOnLoadMethod]
		private static void StopBeforeValuesCouldBeKept()
		{
			AssemblyReloadEvents.beforeAssemblyReload += Stop;
			EditorApplication.playModeStateChanged += _ => Stop();
			EditorSceneManager.sceneSaving += (_, _) => Stop();
			PrefabStage.prefabSaving += _ => Stop();
		}

		public static void Add(TweenAnimation animation)
		{
			TweenCore tween = animation.CreatePreview(out Action restore);
			if (tween == null)
			{
				Debug.LogWarning($"Nothing to preview on '{animation.name}': a suitable component or path points are missing.", animation);
				return;
			}

			if (!IsRunning)
			{
				_lastTime = EditorApplication.timeSinceStartup;
				_held = 0f;
				EditorApplication.update += Update;
			}

			Running.Add((tween, restore));
		}

		public static void Stop()
		{
			EditorApplication.update -= Update;
			// Newest first, so the oldest snapshot wins on a shared object.
			for (int index = Running.Count - 1; index >= 0; index--)
			{
				Running[index].Tween.Kill();
				Running[index].Restore();
			}

			Running.Clear();
			Repaint();
		}

		internal static void Advance(float deltaTime)
		{
			bool finished = true;
			foreach ((TweenCore tween, _) in Running)
			{
				tween.Tick(deltaTime);
				finished &= !tween.IsPlaying;
			}

			if (finished && (_held += deltaTime) >= HoldSeconds)
			{
				Stop();
				return;
			}

			Repaint();
		}

		private static void Update()
		{
			double now = EditorApplication.timeSinceStartup;
			float delta = (float)(now - _lastTime);
			_lastTime = now;
			Advance(delta);
		}

		private static void Repaint()
		{
			EditorApplication.QueuePlayerLoopUpdate();
			SceneView.RepaintAll();
			UnityEditorInternal.InternalEditorUtility.RepaintAllViews();
		}
	}
}
