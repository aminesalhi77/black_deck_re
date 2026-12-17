namespace Grpc.Net.Client.Internal.Retry;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ChannelRetryThrottling
{
	[NullableContext(0)]
	private static class Log
	{
		[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
		[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
		private static readonly Action<ILogger, Boolean, Exception> __RetryThrottlingActiveChangedCallback; //Field offset: 0x0

		private static Log() { }

		[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
		[LoggerMessage(Level = LogLevel::Trace (0), EventId = 1, EventName = "RetryThrottlingActiveChanged", Message = "Retry throttling active state changed. New value: {RetryThrottlingActive}")]
		[NullableContext(1)]
		public static void RetryThrottlingActiveChanged(ILogger logger, bool retryThrottlingActive) { }

	}

	private readonly object _lock; //Field offset: 0x10
	private readonly double _tokenRatio; //Field offset: 0x18
	private readonly int _maxTokens; //Field offset: 0x20
	private readonly ILogger _logger; //Field offset: 0x28
	private double _tokenCount; //Field offset: 0x30
	private readonly double _tokenThreshold; //Field offset: 0x38
	private bool _isRetryThrottlingActive; //Field offset: 0x40

	public ChannelRetryThrottling(int maxTokens, double tokenRatio, ILoggerFactory loggerFactory) { }

	public void CallFailure() { }

	public void CallSuccess() { }

	public bool IsRetryThrottlingActive() { }

	private void UpdateRetryThrottlingActive() { }

}

