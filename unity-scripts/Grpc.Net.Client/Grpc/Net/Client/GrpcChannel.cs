using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using Grpc.Core;
using Grpc.Net.Client.Configuration;
using Grpc.Net.Client.Internal;
using Grpc.Net.Client.Internal.Retry;
using Grpc.Net.Compression;
using Microsoft.Extensions.Logging;

namespace Grpc.Net.Client;

[DebuggerDisplay("{DebuggerToString(),nq}")]
public sealed class GrpcChannel : ChannelBase, IDisposable
{
	private readonly struct MethodKey(string? service, string? method) : IEquatable<MethodKey>
	{
		public string? Service { get; } = null;

		public string? Method { get; } = null;

		public override bool Equals(object? obj)
		{
			return false;
		}

		public bool Equals(MethodKey other)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}

	private static class Log
	{
		[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
		private static readonly Action<ILogger, string, Exception?> __AddressPathUnusedCallback;

		[GeneratedCode("Microsoft.Extensions.Logging.Generators", "6.0.5.2210")]
		[LoggerMessage(Level = LogLevel.Debug, EventId = 1, EventName = "AddressPathUnused", Message = "The path in the channel's address '{Address}' won't be used when making gRPC calls. A DelegatingHandler can be used to include a path with gRPC calls. See https://aka.ms/aspnet/grpc/subdir for details.")]
		public static void AddressPathUnused(ILogger logger, string address)
		{
		}
	}

	private readonly struct HttpHandlerContext(HttpHandlerType HttpHandlerType, TimeSpan? ConnectTimeout = null, TimeSpan? ConnectionIdleTimeout = null) : IEquatable<HttpHandlerContext>
	{
		public HttpHandlerType HttpHandlerType { get; } = HttpHandlerType.SocketsHttpHandler;

		public TimeSpan? ConnectTimeout { get; } = null;

		public TimeSpan? ConnectionIdleTimeout { get; } = null;

		[CompilerGenerated]
		public override string ToString()
		{
			return null;
		}

		[CompilerGenerated]
		private bool PrintMembers(StringBuilder builder)
		{
			return false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return 0;
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			return false;
		}

		[CompilerGenerated]
		public bool Equals(HttpHandlerContext other)
		{
			return false;
		}

		[CompilerGenerated]
		public void Deconstruct(out HttpHandlerType HttpHandlerType, out TimeSpan? ConnectTimeout, out TimeSpan? ConnectionIdleTimeout)
		{
			HttpHandlerType = default;
			ConnectTimeout = null;
			ConnectionIdleTimeout = null;
		}
	}

	private readonly object _lock;

	private readonly ThreadSafeLookup<IMethod, GrpcMethodInfo> _methodInfoCache;

	private readonly Func<IMethod, GrpcMethodInfo> _createMethodInfoFunc;

	private readonly Dictionary<MethodKey, MethodConfig>? _serviceConfigMethods;

	private readonly bool _isSecure;

	private readonly List<CallCredentials>? _callCredentials;

	private readonly HashSet<IDisposable> _activeCalls;

	private readonly TimeSpan? ConnectTimeout;

	private readonly TimeSpan? ConnectionIdleTimeout;

	internal long CurrentRetryBufferSize;

	internal ISystemClock Clock;

	internal IOperatingSystem OperatingSystem;

	internal IRandomGenerator RandomGenerator;

	internal IDebugger Debugger;

	internal bool DisableClientDeadline;

	internal long MaxTimerDueTime;

	private readonly bool _shouldDisposeHttpClient;

	internal Uri Address { get; }

	internal HttpMessageInvoker HttpInvoker { get; }

	internal HttpHandlerType HttpHandlerType { get; }

	internal int? SendMaxMessageSize { get; }

	internal int? ReceiveMaxMessageSize { get; }

	internal int? MaxRetryAttempts { get; }

	internal long? MaxRetryBufferSize { get; }

	internal long? MaxRetryBufferPerCallSize { get; }

	internal ILoggerFactory LoggerFactory { get; }

	internal ILogger Logger { get; }

	internal bool ThrowOperationCanceledOnCancellation { get; }

	internal bool UnsafeUseInsecureChannelCallCredentials { get; }

	internal bool IsSecure => false;

	internal List<CallCredentials>? CallCredentials => null;

	internal Dictionary<string, ICompressionProvider> CompressionProviders { get; }

	internal string MessageAcceptEncoding { get; }

	internal bool Disposed { get; private set; }

	internal Version HttpVersion { get; }

	internal ChannelRetryThrottling? RetryThrottling { get; }

	internal GrpcChannel(Uri address, GrpcChannelOptions channelOptions)
		: base(null)
	{
	}

	private bool ValidateWinHttpHandlerOperatingSystemVersion()
	{
		return false;
	}

	private void ResolveCredentials(GrpcChannelOptions channelOptions, out bool isSecure, out List<CallCredentials>? callCredentials)
	{
		isSecure = default;
		callCredentials = null;
	}

	private static HttpHandlerContext CalculateHandlerContext(ILogger logger, Uri address, bool isSecure, GrpcChannelOptions channelOptions)
	{
		return default;
	}

	private ChannelRetryThrottling CreateChannelRetryThrottling(RetryThrottlingPolicy retryThrottling)
	{
		return null;
	}

	private static Dictionary<MethodKey, MethodConfig> CreateServiceConfigMethods(ServiceConfig serviceConfig)
	{
		return null;
	}

	private HttpMessageInvoker CreateInternalHttpInvoker(HttpMessageHandler? handler)
	{
		return null;
	}

	internal void RegisterActiveCall(IDisposable grpcCall)
	{
	}

	internal void FinishActiveCall(IDisposable grpcCall)
	{
	}

	internal GrpcMethodInfo GetCachedGrpcMethodInfo(IMethod method)
	{
		return null;
	}

	private GrpcMethodInfo CreateMethodInfo(IMethod method)
	{
		return null;
	}

	private MethodConfig ResolveMethodConfig(IMethod method)
	{
		return null;
	}

	private static Dictionary<string, ICompressionProvider> ResolveCompressionProviders(IList<ICompressionProvider>? compressionProviders)
	{
		return null;
	}

	private void ValidateChannelCredentials()
	{
	}

	public override CallInvoker CreateCallInvoker()
	{
		return null;
	}

	public static GrpcChannel ForAddress(Uri address, GrpcChannelOptions channelOptions)
	{
		return null;
	}

	public void Dispose()
	{
	}

	internal bool TryAddToRetryBuffer(long messageSize)
	{
		return false;
	}

	internal void RemoveFromRetryBuffer(long messageSize)
	{
	}

	internal int GetRandomNumber(int minValue, int maxValue)
	{
		return 0;
	}
}
