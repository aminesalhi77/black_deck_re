using System;

namespace Microsoft.Extensions.Logging.Abstractions;

public class NullLogger : ILogger
{
	public static NullLogger Instance { get; }

	private NullLogger()
	{
	}

	public IDisposable BeginScope<TState>(TState state) where TState : notnull
	{
		return null;
	}

	public bool IsEnabled(LogLevel logLevel)
	{
		return false;
	}

	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
	{
	}
}
