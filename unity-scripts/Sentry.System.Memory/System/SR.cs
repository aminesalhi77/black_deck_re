using System.Resources;
using System.Runtime.CompilerServices;

namespace System;

internal static class SR
{
	private static ResourceManager s_resourceManager;

	private static ResourceManager ResourceManager => null;

	internal static Type ResourceType { get; }

	internal static string NotSupported_CannotCallEqualsOnSpan => null;

	internal static string NotSupported_CannotCallGetHashCodeOnSpan => null;

	internal static string Argument_InvalidTypeWithPointersNotSupported => null;

	internal static string Argument_DestinationTooShort => null;

	internal static string Argument_BadFormatSpecifier => null;

	internal static string Argument_GWithPrecisionNotSupported => null;

	internal static string Argument_PrecisionTooLarge => null;

	internal static string EndPositionNotReached => null;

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
