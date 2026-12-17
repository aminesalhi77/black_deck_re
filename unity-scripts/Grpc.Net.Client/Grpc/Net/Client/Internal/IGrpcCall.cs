using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Grpc.Core;

namespace Grpc.Net.Client.Internal;

internal interface IGrpcCall<TRequest, TResponse> : IDisposable, IEnumerable<KeyValuePair<string, object>>, IEnumerable where TRequest : class where TResponse : class
{
	object? CallWrapper { set; }

	bool Disposed { get; }

	int MessagesRead { get; }

	Task<TResponse> GetResponseAsync();

	Task<Metadata> GetResponseHeadersAsync();

	Status GetStatus();

	Metadata GetTrailers();

	void StartUnary(TRequest request);
}
