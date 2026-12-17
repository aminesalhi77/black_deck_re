namespace Sentry.Unity;

internal class TimeDebounceBase : IUnityLogMessageDebounce
{
	protected TimeSpan DebounceOffset; //Field offset: 0x10
	private Nullable<DateTimeOffset> _barrierOffset; //Field offset: 0x18

	private static DateTimeOffset Now
	{
		private get { } //Length: 80
	}

	public TimeDebounceBase() { }

	public override bool Debounced() { }

	private static DateTimeOffset get_Now() { }

}

