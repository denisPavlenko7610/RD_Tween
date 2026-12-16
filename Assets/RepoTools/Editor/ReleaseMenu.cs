using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using Debug = UnityEngine.Debug;

namespace RD.RepoTools
{
	/// <summary>
	/// Asset Store release menu. Tools/Release.ps1 bumps the version and validates the package; the export runs
	/// in this editor, so the project can stay open.
	/// </summary>
	public static class ReleaseMenu
	{
		private const string MenuRoot = "Tools/RD/Release/";
		private const string ScriptRelativePath = "Tools/Release.ps1";
		private const string ProductRelativePath = "Tools/product.json";
		private const string ProgressTitle = "Asset Store package";

		private static readonly ConcurrentQueue<string> Lines = new ConcurrentQueue<string>();
		private static Process _process;
		private static bool _completed;
		private static int _exitCode;
		private static bool _export;

		[InitializeOnEnterPlayMode]
		private static void ResetState(EnterPlayModeOptions options)
		{
			DetachUpdate();
			_process = null;
			_completed = false;

			while (Lines.TryDequeue(out _))
			{
			}
		}

		[MenuItem(MenuRoot + "Show Version")]
		private static void ShowVersion()
		{
			Debug.Log("Asset Store product version: " + ReadField("version"));
		}

		[MenuItem(MenuRoot + "Validate Package")]
		private static void Validate()
		{
			Run("-Check", false, null);
		}

		[MenuItem(MenuRoot + "Rebuild Package (same version)")]
		private static void Rebuild()
		{
			Run("-NoBuild", true, "Rebuild the package for " + ReadField("version") + "?");
		}

		[MenuItem(MenuRoot + "Bump Patch and Build")]
		private static void BumpPatch()
		{
			Run("-Bump patch -NoBuild", true, "Bump " + ReadField("version") + " (patch) and build the package?");
		}

		[MenuItem(MenuRoot + "Bump Minor and Build")]
		private static void BumpMinor()
		{
			Run("-Bump minor -NoBuild", true, "Bump " + ReadField("version") + " (minor) and build the package?");
		}

		[MenuItem(MenuRoot + "Bump Major and Build")]
		private static void BumpMajor()
		{
			Run("-Bump major -NoBuild", true, "Bump " + ReadField("version") + " (major) and build the package?");
		}

		[MenuItem(MenuRoot + "Open Build Folder")]
		private static void OpenBuildFolder()
		{
			var folder = Path.Combine(RepositoryRoot(), "Build");
			if (Directory.Exists(folder))
			{
				EditorUtility.RevealInFinder(folder);
			}
			else
			{
				Debug.LogWarning("No Build folder yet. Run a build first.");
			}
		}

		private static void Run(string arguments, bool export, string question)
		{
			if (_process != null && !_process.HasExited)
			{
				Debug.LogWarning("A release step is already running.");
				return;
			}

			if (question != null && !EditorUtility.DisplayDialog(ProgressTitle, question, "Build", "Cancel"))
			{
				return;
			}

			var script = Path.Combine(RepositoryRoot(), ScriptRelativePath);
			var info = new ProcessStartInfo
			{
				FileName = "powershell",
				Arguments = "-NoProfile -ExecutionPolicy Bypass -File \"" + script + "\" " + arguments,
				WorkingDirectory = RepositoryRoot(),
				UseShellExecute = false,
				CreateNoWindow = true,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				StandardOutputEncoding = Encoding.UTF8,
				StandardErrorEncoding = Encoding.UTF8
			};

			_completed = false;
			_export = export;
			_process = new Process { StartInfo = info, EnableRaisingEvents = true };
			_process.OutputDataReceived += (_, e) => Enqueue(e.Data);
			_process.ErrorDataReceived += (_, e) => Enqueue(e.Data);
			_process.Exited += (_, _) =>
			{
				_exitCode = _process.ExitCode;
				_completed = true;
			};

			try
			{
				_process.Start();
				_process.BeginOutputReadLine();
				_process.BeginErrorReadLine();
			}
			catch (Exception exception)
			{
				Debug.LogError("Could not start the release script: " + exception.Message);
				_process = null;
				return;
			}

			EditorApplication.update += Poll;
		}

		private static void Enqueue(string line)
		{
			if (!string.IsNullOrWhiteSpace(line))
			{
				Lines.Enqueue(line);
			}
		}

		private static void Poll()
		{
			var last = string.Empty;
			while (Lines.TryDequeue(out var line))
			{
				last = line;
				Debug.Log(line);
			}

			if (!_completed)
			{
				EditorUtility.DisplayProgressBar(ProgressTitle, string.IsNullOrEmpty(last) ? "Working..." : Trim(last), 0.5f);
				return;
			}

			DetachUpdate();
			Finish();
		}

		private static void Finish()
		{
			var exitCode = _exitCode;
			_process.Dispose();
			_process = null;

			if (exitCode != 0)
			{
				Debug.LogError("Release script failed (exit code " + exitCode + "). Fix the errors above and try again.");
				return;
			}

			if (!_export)
			{
				Debug.Log("Package validation passed.");
				return;
			}

			AssetDatabase.Refresh();
			Export();
		}

		private static void Export()
		{
			var root = RepositoryRoot();
			var folder = Path.Combine(root, "Build");
			Directory.CreateDirectory(folder);
			var path = Path.Combine(folder, ReadField("outputPrefix") + "-" + ReadField("version") + ".unitypackage");

			AssetDatabase.ExportPackage(ReadField("assetRoot"), path, ExportPackageOptions.Recurse);

			if (File.Exists(path))
			{
				Debug.Log("Asset Store package is ready: " + path + " (" + new FileInfo(path).Length / 1024 + " KB)");
				EditorUtility.RevealInFinder(path);
			}
			else
			{
				Debug.LogError("Export finished but the package was not created: " + path);
			}
		}

		private static void DetachUpdate()
		{
			EditorApplication.update -= Poll;
			EditorUtility.ClearProgressBar();
		}

		private static string Trim(string line)
		{
			return line.Length > 100 ? line.Substring(0, 100) : line;
		}

		private static string ReadField(string name)
		{
			var text = File.ReadAllText(Path.Combine(RepositoryRoot(), ProductRelativePath));
			var match = Regex.Match(text, "\"" + name + "\"\\s*:\\s*\"([^\"]+)\"");
			return match.Success ? match.Groups[1].Value : "unknown";
		}

		private static string RepositoryRoot()
		{
			return Directory.GetParent(UnityEngine.Application.dataPath).FullName;
		}
	}
}
