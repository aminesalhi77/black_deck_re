namespace Microsoft.Extensions.Logging.Abstractions;

[Nullable(0)]
[NullableContext(1)]
public class NullLogger : ILogger
{
	[CompilerGenerated]
	private static readonly NullLogger <Instance>k__BackingField; //Field offset: 0x0

	public static NullLogger Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static NullLogger() { }

	private NullLogger() { }

	public override IDisposable BeginScope(TState state) { }

	[CompilerGenerated]
	public static NullLogger get_Instance() { }

	public override bool IsEnabled(LogLevel logLevel) { }

	[NullableContext(2)]
	public override void Log(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, String> formatter) { }

}

