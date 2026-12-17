using System;

namespace Microsoft.Extensions.Logging.Abstractions;

public class NullLoggerFactory : ILoggerFactory, IDisposable
{
	public static readonly NullLoggerFactory Instance;

	public ILogger CreateLogger(string name)
	{
		return null;
	}

	public void Dispose()
	{
	}
}
