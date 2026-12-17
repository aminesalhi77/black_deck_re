using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Grpc.Core;

namespace Grpc.Net.Client.Internal;

[DebuggerDisplay("{Channel}")]
internal sealed class HttpClientCallInvoker : CallInvoker
{
	private static class Callbacks<TRequest, TResponse> where TRequest : class where TResponse : class
	{
		internal static readonly Func<object, Task<Metadata>> GetResponseHeadersAsync;

		internal static readonly Func<object, Status> GetStatus;

		internal static readonly Func<object, Metadata> GetTrailers;

		internal static readonly Action<object> Dispose;
	}

	internal GrpcChannel Channel { get; }

	public HttpClientCallInvoker(GrpcChannel channel)
	{
	}

	public override AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(Method<TRequest, TResponse> method, string? host, CallOptions options, TRequest request)
	{
		return null;
	}

	public override TResponse BlockingUnaryCall<TRequest, TResponse>(Method<TRequest, TResponse> method, string? host, CallOptions options, TRequest request)
	{
		return null;
	}

	private static IGrpcCall<TRequest, TResponse> CreateRootGrpcCall<TRequest, TResponse>(GrpcChannel channel, Method<TRequest, TResponse> method, CallOptions options) where TRequest : class where TResponse : class
	{
		return null;
	}

	private void PrepareForDebugging<TRequest, TResponse>(IGrpcCall<TRequest, TResponse> call, object callWrapper) where TRequest : class where TResponse : class
	{
	}

	public static GrpcCall<TRequest, TResponse> CreateGrpcCall<TRequest, TResponse>(GrpcChannel channel, Method<TRequest, TResponse> method, CallOptions options, int attempt, bool forceAsyncHttpResponse, object? callWrapper) where TRequest : class where TResponse : class
	{
		return null;
	}
}
