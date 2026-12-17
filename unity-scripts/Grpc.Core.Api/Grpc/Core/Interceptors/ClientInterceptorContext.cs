namespace Grpc.Core.Interceptors;

public struct ClientInterceptorContext<TRequest, TResponse>(Method<TRequest, TResponse> method, string? host, CallOptions options) where TRequest : class where TResponse : class
{
	public Method<TRequest, TResponse> Method { get; } = null;

	public string? Host { get; } = null;

	public CallOptions Options { get; } = default;
}
