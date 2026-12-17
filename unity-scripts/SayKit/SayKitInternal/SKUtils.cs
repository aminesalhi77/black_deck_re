using System;
using UnityEngine;

namespace SayKitInternal;

public class SKUtils
{
	public static int currentTimestamp => 0;

	public static long currentTimestampMs => 0L;

	public static T FindComponentOnRootObjects<T>() where T : notnull, Component
	{
		return null;
	}

	public static string GetScriptingDefineSymbols()
	{
		return null;
	}

	public static T DeepCopy<T>(T obj) where T : notnull
	{
		return default;
	}

	public static string CheckNullString(string value)
	{
		return null;
	}

	public static string GetIAPVersion()
	{
		return null;
	}

	public static void SaveFile(string path, string fileName, string content)
	{
	}

	public static void HandleError(string message)
	{
	}

	public static string GetAppKey()
	{
		return null;
	}

	internal static void SetupCanvas(Canvas canvas)
	{
	}

	public static bool CheckXcodeVersion16()
	{
		return false;
	}

	public static void CheckInit(Action action)
	{
	}
}
