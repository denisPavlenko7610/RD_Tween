using System;
using System.Diagnostics;
using UnityEngine;

namespace RD.Tween.Internal
{
	public static partial class UnityLogger
	{
		public static bool IsEnabled { get; set; } = true;

		[Conditional("UNITY_EDITOR")]
		[Conditional("DEBUG")]
		public static void Log(string message, UnityEngine.Object context = null)
		{
			if (!IsEnabled)
			{
				return;
			}

			UnityEngine.Debug.Log(message, context);
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("DEBUG")]
		public static void LogWarning(string message, UnityEngine.Object context = null)
		{
			if (!IsEnabled)
			{
				return;
			}

			UnityEngine.Debug.LogWarning(message, context);
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("DEBUG")]
		public static void LogError(string message, UnityEngine.Object context = null)
		{
			if (!IsEnabled)
			{
				return;
			}

			UnityEngine.Debug.LogError(message, context);
		}

		[Conditional("UNITY_EDITOR")]
		[Conditional("DEBUG")]
		public static void LogException(Exception exception, UnityEngine.Object context = null)
		{
			if (!IsEnabled)
			{
				return;
			}

			UnityEngine.Debug.LogException(exception, context);
		}
	}
}
