using System;

namespace Sentry.Unity;

internal class TimeDebounceBase : IUnityLogMessageDebounce
{
	protected TimeSpan DebounceOffset;

	private DateTimeOffset? _barrierOffset;

	private static DateTimeOffset Now => default;

	public bool Debounced()
	{
		return false;
	}
}
