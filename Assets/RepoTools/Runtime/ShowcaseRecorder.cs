using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using RD.Tween.Examples;
using UnityEngine;

namespace RD.RepoTools
{
	/// <summary>
	/// Store video capture. Start the player with
	/// <c>-showcase-record &lt;out.mp4&gt; -ffmpeg &lt;ffmpeg.exe&gt; [-tab-seconds 8]</c>: it plays every tab at a fixed
	/// 60 fps, pipes raw frames into ffmpeg and quits. Not part of the Asset Store package.
	/// </summary>
	public sealed class ShowcaseRecorder : MonoBehaviour
	{
		private const int Fps = 60;

		private string _output;
		private string _ffmpeg;
		private float _tabSeconds = 8f;
		private Process _process;
		private Stream _pipe;
		private Texture2D _frame;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Install()
		{
			string output = Arg("-showcase-record");
			if (output == null)
			{
				return;
			}

			var host = new GameObject("[ShowcaseRecorder]").AddComponent<ShowcaseRecorder>();
			host._output = output;
			host._ffmpeg = Arg("-ffmpeg") ?? "ffmpeg";
			if (float.TryParse(Arg("-tab-seconds"), System.Globalization.NumberStyles.Float,
				    System.Globalization.CultureInfo.InvariantCulture, out float seconds))
			{
				host._tabSeconds = seconds;
			}
		}

		private static string Arg(string name)
		{
			string[] args = Environment.GetCommandLineArgs();
			int index = Array.IndexOf(args, name);
			return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
		}

		private IEnumerator Start()
		{
			ShowcaseController controller = null;
			while (controller == null || controller.PageCount == 0)
			{
				controller = FindAnyObjectByType<ShowcaseController>();
				yield return null;
			}

			Time.captureFramerate = Fps;
			int width = Screen.width, height = Screen.height;
			_frame = new Texture2D(width, height, TextureFormat.RGBA32, false);
			Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(_output)));
			_process = Process.Start(new ProcessStartInfo
			{
				FileName = _ffmpeg,
				Arguments = $"-y -loglevel error -f rawvideo -pix_fmt rgba -s {width}x{height} -r {Fps} -i - " +
				            "-vf vflip -c:v libx264 -preset slow -crf 18 -pix_fmt yuv420p -movflags +faststart " +
				            $"\"{_output}\"",
				UseShellExecute = false,
				RedirectStandardInput = true,
				CreateNoWindow = true
			});
			_pipe = _process.StandardInput.BaseStream;

			int framesPerTab = Mathf.RoundToInt(_tabSeconds * Fps);
			for (int page = 0; page < controller.PageCount; page++)
			{
				controller.ShowPage(page);
				for (int i = 0; i < framesPerTab; i++)
				{
					yield return new WaitForEndOfFrame();
					_frame.ReadPixels(new Rect(0, 0, width, height), 0, 0, false);
					byte[] data = _frame.GetRawTextureData();
					_pipe.Write(data, 0, data.Length);
				}
			}

			_pipe.Close();
			_process.WaitForExit();
			Application.Quit();
		}
	}
}
