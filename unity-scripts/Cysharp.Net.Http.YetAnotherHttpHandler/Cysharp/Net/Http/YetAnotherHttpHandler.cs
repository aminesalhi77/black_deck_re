using System;
using System.IO.Pipelines;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Cysharp.Net.Http;

public class YetAnotherHttpHandler : HttpMessageHandler
{
	private readonly NativeClientSettings _settings;

	private bool _disposed;

	private NativeHttpHandlerCore? _handler;

	public TimeSpan? PoolIdleTimeout
	{
		set
		{
		}
	}

	public ulong? MaxIdlePerHost
	{
		set
		{
		}
	}

	public bool? Http2Only
	{
		set
		{
		}
	}

	public bool? Http2AdaptiveWindow
	{
		set
		{
		}
	}

	public TimeSpan? ConnectTimeout
	{
		set
		{
		}
	}

	public TimeSpan? Http2KeepAliveInterval
	{
		set
		{
		}
	}

	public TimeSpan? Http2KeepAliveTimeout
	{
		set
		{
		}
	}

	public bool? Http2KeepAliveWhileIdle
	{
		set
		{
		}
	}

	public ulong? Http2InitialMaxSendStreams
	{
		set
		{
		}
	}

	public PipeOptions? ResponsePipeOptions
	{
		set
		{
		}
	}

	private NativeHttpHandlerCore SetupHandler()
	{
		return null;
	}

	protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		return null;
	}

	protected override void Dispose(bool disposing)
	{
	}

	private void ThrowIfDisposed()
	{
	}
}
