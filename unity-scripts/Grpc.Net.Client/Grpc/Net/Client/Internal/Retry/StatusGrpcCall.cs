using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Grpc.Core;

namespace Grpc.Net.Client.Internal.Retry;

internal sealed class StatusGrpcCall<TRequest, TResponse> : IGrpcCall<TRequest, TResponse>, IDisposable, IEnumerable<KeyValuePair<string, object>>, IEnumerable where TRequest : class where TResponse : class
{
	private readonly Status _status;

	private readonly GrpcChannel _channel;

	private readonly Method<TRequest, TResponse> _method;

	private readonly TRequest? _request;

	public bool Disposed => false;

	public int MessagesRead { get; }

	public object? CallWrapper { set; }

	public StatusGrpcCall(Status status, GrpcChannel channel, Method<TRequest, TResponse> method, int messagesRead, TRequest? request)
	{
	}

	public void Dispose()
	{
	}

	public Task<TResponse> GetResponseAsync()
	{
		return null;
	}

	public Task<Metadata> GetResponseHeadersAsync()
	{
		return null;
	}

	private Task<T> CreateErrorTask<T>() where T : notnull
	{
		return null;
	}

	public Status GetStatus()
	{
		return default;
	}

	public Metadata GetTrailers()
	{
		return null;
	}

	public void StartUnary(TRequest request)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		return null;
	}
}
