using System;
using SRDebugger.Services;

public static class SRDebug
{
	public const string Version = "1.12.1";

	public static Action<ConsoleEntry> CopyConsoleItemCallback;

	public static bool IsInitialized { get; private set; }

	public static IDebugService Instance => null;

	public static void Init()
	{
	}

	public static Action<ConsoleEntry> GetDefaultCopyConsoleItemCallback()
	{
		return null;
	}
}
