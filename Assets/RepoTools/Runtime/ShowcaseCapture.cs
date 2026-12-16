using System;
using System.Collections;
using System.IO;
using RD.Tween.Examples;
using UnityEngine;

namespace RD.RepoTools
{
	/// <summary>
	/// Store media capture. When the player starts with -showcase-capture &lt;folder&gt;, it visits every showcase tab,
	/// saves screenshots and quits. Not part of the Asset Store package.
	/// </summary>
	public sealed class ShowcaseCapture : MonoBehaviour
	{
		private static readonly float[] Moments = { 1.3f, 2.8f };

		private string _folder;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Install()
		{
			string[] args = Environment.GetCommandLineArgs();
			int index = Array.IndexOf(args, "-showcase-capture");
			if (index < 0 || index + 1 >= args.Length)
			{
				return;
			}

			var host = new GameObject("[ShowcaseCapture]").AddComponent<ShowcaseCapture>();
			host._folder = args[index + 1];
		}

		private static void Save(string path)
		{
			var texture = new Texture2D(Screen.width, Screen.height, TextureFormat.RGBA32, false);
			texture.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0, false);
			texture.Apply(false);
			File.WriteAllBytes(path, texture.GetRawTextureData());
			Destroy(texture);
		}

		private IEnumerator Start()
		{
			Directory.CreateDirectory(_folder);
			ShowcaseController controller = null;
			while (controller == null || controller.PageCount == 0)
			{
				controller = FindAnyObjectByType<ShowcaseController>();
				yield return null;
			}

			yield return new WaitForSecondsRealtime(1f);
			for (int page = 0; page < controller.PageCount; page++)
			{
				controller.ShowPage(page);
				float elapsed = 0f;
				for (int shot = 0; shot < Moments.Length; shot++)
				{
					yield return new WaitForSecondsRealtime(Moments[shot] - elapsed);
					elapsed = Moments[shot];
					yield return new WaitForEndOfFrame();
					Save(Path.Combine(_folder, $"tab{page + 1}_{shot + 1}_{Screen.width}x{Screen.height}.rgba"));
				}
			}

			yield return new WaitForSecondsRealtime(0.5f);
			Application.Quit();
		}
	}
}
