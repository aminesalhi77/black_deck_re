using System.Resources;

namespace System;

internal static class SR
{
	private static readonly bool s_usingResourceKeys;

	private static ResourceManager s_resourceManager;

	internal static ResourceManager ResourceManager => null;

	internal static string AdvanceToInvalidCursor => null;

	internal static string ArgumentOutOfRange_NeedPosNum => null;

	internal static string ConcurrentOperationsNotSupported => null;

	internal static string FlushCanceledOnPipeWriter => null;

	internal static string GetResultBeforeCompleted => null;

	internal static string InvalidExaminedOrConsumedPosition => null;

	internal static string InvalidExaminedPosition => null;

	internal static string InvalidZeroByteRead => null;

	internal static string ObjectDisposed_StreamClosed => null;

	internal static string NoReadingOperationToComplete => null;

	internal static string NotSupported_UnreadableStream => null;

	internal static string NotSupported_UnwritableStream => null;

	internal static string ReadCanceledOnPipeReader => null;

	internal static string ReadingAfterCompleted => null;

	internal static string ReadingIsInProgress => null;

	internal static string WritingAfterCompleted => null;

	private static bool GetUsingResourceKeysSwitchValue()
	{
		return false;
	}

	internal static bool UsingResourceKeys()
	{
		return false;
	}

	private static string GetResourceString(string resourceKey)
	{
		return null;
	}
}
