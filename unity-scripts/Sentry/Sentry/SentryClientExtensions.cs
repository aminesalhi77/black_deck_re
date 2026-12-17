using System;
using System.ComponentModel;

namespace Sentry;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class SentryClientExtensions
{
	internal static SentryOptions? SentryOptionsForTestingOnly { get; }

	public static SentryId CaptureException(this ISentryClient client, Exception ex)
	{
		return default;
	}

	public static SentryId CaptureMessage(this ISentryClient client, string message, SentryLevel level = SentryLevel.Info)
	{
		return default;
	}

	public static void Flush(this ISentryClient client, TimeSpan timeout)
	{
	}

	internal static SentryOptions GetSentryOptions(this ISentryClient clientOrHub)
	{
		return null;
	}
}
