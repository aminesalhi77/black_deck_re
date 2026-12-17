namespace Grpc.Net.Client.Internal;

[NullableContext(1)]
internal interface IGrpcCall : IDisposable, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable
{

	[Nullable(2)]
	public object CallWrapper
	{
		[NullableContext(2)]
		 set { } //Length: 0
	}

	public bool Disposed
	{
		 get { } //Length: 0
	}

	public int MessagesRead
	{
		 get { } //Length: 0
	}

	public bool get_Disposed() { }

	public int get_MessagesRead() { }

	public Task<TResponse> GetResponseAsync() { }

	public Task<Metadata> GetResponseHeadersAsync() { }

	public Status GetStatus() { }

	public Metadata GetTrailers() { }

	[NullableContext(2)]
	public void set_CallWrapper(object value) { }

	public void StartUnary(TRequest request) { }

}

