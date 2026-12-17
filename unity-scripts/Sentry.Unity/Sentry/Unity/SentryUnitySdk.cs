using System;
using System.IO;

namespace Sentry.Unity;

internal class SentryUnitySdk
{
	private readonly SentryUnityOptions _options;

	private IDisposable _dotnetSdk;

	private FileStream? _lockFile;

	private SentryUnitySdk(SentryUnityOptions options)
	{
	}

	internal static SentryUnitySdk Init(SentryUnityOptions options)
	{
		return null;
	}

	public void Close()
	{
	}

	public SentryUnity.CrashedLastRun CrashedLastRun()
	{
		return SentryUnity.CrashedLastRun.Unknown;
	}
}
