namespace Microsoft.Extensions.Logging.Abstractions;

public class NullLoggerFactory : ILoggerFactory, IDisposable
{
	[Nullable(1)]
	public static readonly NullLoggerFactory Instance; //Field offset: 0x0

	private static NullLoggerFactory() { }

	public NullLoggerFactory() { }

	[NullableContext(1)]
	public override ILogger CreateLogger(string name) { }

	public override void Dispose() { }

}

