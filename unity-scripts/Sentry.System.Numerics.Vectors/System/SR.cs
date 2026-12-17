using System.Resources;
using System.Runtime.CompilerServices;

namespace System;

internal static class SR
{
	private static ResourceManager s_resourceManager;

	private static ResourceManager ResourceManager => null;

	internal static Type ResourceType { get; }

	internal static string Arg_ArgumentOutOfRangeException => null;

	internal static string Arg_TypeNotSupported => null;

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static bool UsingResourceKeys()
	{
		return false;
	}

	internal static string GetResourceString(string resourceKey, string defaultString)
	{
		return null;
	}

	internal static string Format(string resourceFormat, object p1)
	{
		return null;
	}
}
