namespace Microsoft.Extensions.Logging;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class LoggerFactoryExtensions
{

	[Extension]
	public static ILogger CreateLogger(ILoggerFactory factory, Type type) { }

}

