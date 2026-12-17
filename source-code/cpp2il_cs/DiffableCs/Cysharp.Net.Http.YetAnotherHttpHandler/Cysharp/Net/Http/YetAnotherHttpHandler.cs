namespace Cysharp.Net.Http;

[Nullable(0)]
[NullableContext(2)]
public class YetAnotherHttpHandler : HttpMessageHandler
{
	[Nullable(1)]
	private readonly NativeClientSettings _settings; //Field offset: 0x10
	private bool _disposed; //Field offset: 0x18
	private NativeHttpHandlerCore _handler; //Field offset: 0x20

	public Nullable<TimeSpan> ConnectTimeout
	{
		 set { } //Length: 28
	}

	public Nullable<Boolean> Http2AdaptiveWindow
	{
		 set { } //Length: 28
	}

	public Nullable<UInt64> Http2InitialMaxSendStreams
	{
		 set { } //Length: 28
	}

	public Nullable<TimeSpan> Http2KeepAliveInterval
	{
		 set { } //Length: 28
	}

	public Nullable<TimeSpan> Http2KeepAliveTimeout
	{
		 set { } //Length: 28
	}

	public Nullable<Boolean> Http2KeepAliveWhileIdle
	{
		 set { } //Length: 28
	}

	public Nullable<Boolean> Http2Only
	{
		 set { } //Length: 28
	}

	public Nullable<UInt64> MaxIdlePerHost
	{
		 set { } //Length: 28
	}

	public Nullable<TimeSpan> PoolIdleTimeout
	{
		 set { } //Length: 28
	}

	public PipeOptions ResponsePipeOptions
	{
		 set { } //Length: 28
	}

	public YetAnotherHttpHandler() { }

	protected virtual void Dispose(bool disposing) { }

	[NullableContext(1)]
	protected virtual Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) { }

	public void set_ConnectTimeout(Nullable<TimeSpan> value) { }

	public void set_Http2AdaptiveWindow(Nullable<Boolean> value) { }

	public void set_Http2InitialMaxSendStreams(Nullable<UInt64> value) { }

	public void set_Http2KeepAliveInterval(Nullable<TimeSpan> value) { }

	public void set_Http2KeepAliveTimeout(Nullable<TimeSpan> value) { }

	public void set_Http2KeepAliveWhileIdle(Nullable<Boolean> value) { }

	public void set_Http2Only(Nullable<Boolean> value) { }

	public void set_MaxIdlePerHost(Nullable<UInt64> value) { }

	public void set_PoolIdleTimeout(Nullable<TimeSpan> value) { }

	public void set_ResponsePipeOptions(PipeOptions value) { }

	[NullableContext(1)]
	private NativeHttpHandlerCore SetupHandler() { }

	private void ThrowIfDisposed() { }

}

