using System;
using System.CodeDom.Compiler;
using Microsoft.Extensions.Logging;

namespace Grpc.Net.Client.Internal.Retry;

internal sealed class ChannelRetryThrottling
{
	private static class Log
	{
		[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
		private static readonly Action<ILogger, bool, Exception?> __RetryThrottlingActiveChangedCallback;

		[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
		[LoggerMessage(Level = LogLevel.Trace, EventId = 1, EventName = "RetryThrottlingActiveChanged", Message = "Retry throttling active state changed. New value: {RetryThrottlingActive}")]
		public static void RetryThrottlingActiveChanged(ILogger logger, bool retryThrottlingActive)
		{
		}
	}

	private readonly object _lock;

	private readonly double _tokenRatio;

	private readonly int _maxTokens;

	private readonly ILogger _logger;

	private double _tokenCount;

	private readonly double _tokenThreshold;

	private bool _isRetryThrottlingActive;

	public ChannelRetryThrottling(int maxTokens, double tokenRatio, ILoggerFactory loggerFactory)
	{
	}

	public bool IsRetryThrottlingActive()
	{
		return false;
	}

	public void CallSuccess()
	{
	}

	public void CallFailure()
	{
	}

	private void UpdateRetryThrottlingActive()
	{
	}
}
