using System;
using System.Collections.Generic;
using System.Net.Http;
using Grpc.Core;
using Grpc.Net.Client.Configuration;
using Grpc.Net.Compression;
using Microsoft.Extensions.Logging;

namespace Grpc.Net.Client;

public sealed class GrpcChannelOptions
{
	public ChannelCredentials? Credentials { get; }

	public int? MaxSendMessageSize { get; set; }

	public int? MaxReceiveMessageSize { get; set; }

	public int? MaxRetryAttempts { get; set; }

	public long? MaxRetryBufferSize { get; set; }

	public long? MaxRetryBufferPerCallSize { get; set; }

	public IList<ICompressionProvider>? CompressionProviders { get; }

	public ILoggerFactory? LoggerFactory { get; }

	public HttpClient? HttpClient { get; set; }

	public HttpMessageHandler? HttpHandler { get; }

	public bool DisposeHttpClient { get; }

	public bool ThrowOperationCanceledOnCancellation { get; }

	public bool UnsafeUseInsecureChannelCallCredentials { get; }

	public ServiceConfig? ServiceConfig { get; set; }

	public IServiceProvider? ServiceProvider { get; }

	public Version? HttpVersion { get; }

	internal T ResolveService<T>(T defaultValue) where T : notnull
	{
		return default;
	}
}
