using System.Resources;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => null;

	internal static string ActivityNotStarted => null;

	internal static string ActivityStartAlreadyStarted => null;

	internal static string EndTimeNotUtc => null;

	internal static string OperationNameInvalid => null;

	internal static string KeyAlreadyExist => null;

	private static bool UsingResourceKeys()
	{
		return false;
	}

	internal static string GetResourceString(string resourceKey)
	{
		return null;
	}

	internal static string Format(string resourceFormat, object p1)
	{
		return null;
	}
}
