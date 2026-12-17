namespace Grpc.Net.Client.Internal.Retry;

[Nullable(0)]
[NullableContext(1)]
internal sealed class StatusGrpcCall : IGrpcCall<TRequest, TResponse>, IDisposable, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable
{
	private readonly Status _status; //Field offset: 0x0
	private readonly GrpcChannel _channel; //Field offset: 0x0
	private readonly Method<TRequest, TResponse> _method; //Field offset: 0x0
	[Nullable(2)]
	private readonly TRequest _request; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <MessagesRead>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private object <CallWrapper>k__BackingField; //Field offset: 0x0

	[Nullable(2)]
	public override object CallWrapper
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public override bool Disposed
	{
		 get { } //Length: 8
	}

	public override int MessagesRead
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public StatusGrpcCall`2(Status status, GrpcChannel channel, Method<TRequest, TResponse> method, int messagesRead, TRequest request) { }

	private Task<T> CreateErrorTask() { }

	public override void Dispose() { }

	public override bool get_Disposed() { }

	[CompilerGenerated]
	public override int get_MessagesRead() { }

	public override IEnumerator<KeyValuePair`2<String, Object>> GetEnumerator() { }

	public override Task<TResponse> GetResponseAsync() { }

	public override Task<Metadata> GetResponseHeadersAsync() { }

	public override Status GetStatus() { }

	public override Metadata GetTrailers() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_CallWrapper(object value) { }

	public override void StartUnary(TRequest request) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

