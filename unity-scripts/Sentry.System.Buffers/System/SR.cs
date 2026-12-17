using System.Resources;

namespace System;

internal static class SR
{
	private static ResourceManager s_resourceManager;

	private static ResourceManager ResourceManager => null;

	internal static Type ResourceType { get; }

	internal static string ArgumentException_BufferNotFromPool => null;

	internal static string GetResourceString(string resourceKey, string defaultString)
	{
		return null;
	}
}
