using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace RD.RepoTools
{
	/// <summary>
	/// Regenerates the RD Tween showcase scene and its PanelSettings from code, so the shipped demo never references
	/// assets outside the package. Run from Tools/RD/Showcase/Rebuild Scene or with -executeMethod.
	/// </summary>
	public static class ShowcaseSceneBuilder
	{
		private const string Folder = "Assets/RD/Tween/Demo/Showcase";
		private const string ScenePath = "Assets/RD/Tween/Demo/TweenExample.unity";
		private const string PanelSettingsPath = Folder + "/ShowcasePanelSettings.asset";
		private const string ThemePath = Folder + "/ShowcaseTheme.tss";
		private const string StyleSheetPath = Folder + "/Showcase.uss";
		private const string ControllerType = "RD.Tween.Examples.ShowcaseController, RD.Tween.Examples";

		[MenuItem("Tools/RD/Showcase/Build Capture Player")]
		public static void BuildCapturePlayer()
		{
			var options = new BuildPlayerOptions
			{
				scenes = new[] { ScenePath },
				locationPathName = "Build/Showcase/RDTweenShowcase.exe",
				target = BuildTarget.StandaloneWindows64,
				options = BuildOptions.None
			};

			// The demo uses the pipeline's default material, which a player build strips unless something references it.
			var graphics = new SerializedObject(AssetDatabase.LoadAssetAtPath<UnityEngine.Object>("ProjectSettings/GraphicsSettings.asset"));
			SerializedProperty shaders = graphics.FindProperty("m_AlwaysIncludedShaders");
			int added = shaders.arraySize;
			shaders.InsertArrayElementAtIndex(added);
			shaders.GetArrayElementAtIndex(added).objectReferenceValue = Shader.Find("Standard");
			SerializedProperty instancing = graphics.FindProperty("m_InstancingStripping");
			int instancingMode = instancing.intValue;
			instancing.intValue = 2;
			graphics.ApplyModifiedPropertiesWithoutUndo();

			UnityEditor.Build.Reporting.BuildReport report;
			try
			{
				report = BuildPipeline.BuildPlayer(options);
			}
			finally
			{
				graphics.Update();
				shaders = graphics.FindProperty("m_AlwaysIncludedShaders");
				shaders.DeleteArrayElementAtIndex(added);
				if (shaders.arraySize > added)
				{
					shaders.DeleteArrayElementAtIndex(added);
				}

				graphics.FindProperty("m_InstancingStripping").intValue = instancingMode;

				graphics.ApplyModifiedPropertiesWithoutUndo();
			}

			if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
			{
				throw new InvalidOperationException("Showcase player build failed: " + report.summary.result);
			}

			Debug.Log("Showcase player built: " + options.locationPathName);
		}

		[MenuItem("Tools/RD/Showcase/Rebuild Scene")]
		public static void Build()
		{
			AssetDatabase.Refresh();

			var theme = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath)
				?? throw new InvalidOperationException("Missing " + ThemePath);
			Type controllerType = Type.GetType(ControllerType)
				?? throw new InvalidOperationException("ShowcaseController is not compiled.");

			PanelSettings panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
			if (panel == null)
			{
				panel = ScriptableObject.CreateInstance<PanelSettings>();
				AssetDatabase.CreateAsset(panel, PanelSettingsPath);
			}

			panel.themeStyleSheet = theme;
			panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
			panel.referenceResolution = new Vector2Int(1920, 1080);
			panel.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
			panel.match = 0.5f;
			EditorUtility.SetDirty(panel);

			AssetDatabase.SaveAssets();
			Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

			// Load after NewScene: opening a scene unloads unused assets and would invalidate earlier references.
			panel = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
			var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(StyleSheetPath)
				?? throw new InvalidOperationException("Missing " + StyleSheetPath);

			var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
			var camera = cameraObject.AddComponent<Camera>();
			camera.clearFlags = CameraClearFlags.SolidColor;
			camera.backgroundColor = new Color(0.059f, 0.071f, 0.133f);
			camera.fieldOfView = 40f;
			camera.nearClipPlane = 0.1f;
			camera.farClipPlane = 100f;
			cameraObject.transform.position = new Vector3(0f, 0f, -14f);
			cameraObject.AddComponent<AudioListener>();

			var lightObject = new GameObject("Directional Light");
			var light = lightObject.AddComponent<Light>();
			light.type = LightType.Directional;
			light.intensity = 1.15f;
			light.shadows = LightShadows.None;
			lightObject.transform.rotation = Quaternion.Euler(35f, -30f, 0f);

			RenderSettings.ambientMode = AmbientMode.Flat;
			RenderSettings.ambientLight = new Color(0.42f, 0.45f, 0.6f);
			RenderSettings.skybox = null;

			var showcase = new GameObject("Showcase");
			var document = showcase.AddComponent<UIDocument>();
			document.panelSettings = panel;

			var world = new GameObject("World");
			world.transform.SetParent(showcase.transform, false);
			world.transform.position = new Vector3(1.25f, -0.95f, 0f);

			Component controller = showcase.AddComponent(controllerType);
			var serialized = new SerializedObject(controller);
			serialized.FindProperty("_document").objectReferenceValue = document;
			serialized.FindProperty("_styleSheet").objectReferenceValue = styleSheet;
			serialized.FindProperty("_camera").objectReferenceValue = camera;
			serialized.FindProperty("_worldRoot").objectReferenceValue = world.transform;
			serialized.ApplyModifiedPropertiesWithoutUndo();

			EditorSceneManager.SaveScene(scene, ScenePath);
			AssetDatabase.SaveAssets();
			Debug.Log("Showcase scene rebuilt: " + ScenePath);
		}
	}
}
