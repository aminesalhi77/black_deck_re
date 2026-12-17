namespace Grpc.Net.Client.Internal;

[DebuggerDisplay("{DebuggerToString(),nq}")]
[DebuggerTypeProxy(typeof(HttpContentClientStreamReaderDebugView))]
[Nullable(0)]
[NullableContext(1)]
internal sealed class HttpContentClientStreamReader
{
	[Nullable(0)]
	private sealed class HttpContentClientStreamReaderDebugView
	{

	}

	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	private readonly TaskCompletionSource<ValueTuple`2<HttpResponseMessage, Nullable`1<Status>>> <HttpResponseTcs>k__BackingField; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	public TaskCompletionSource<ValueTuple`2<HttpResponseMessage, Nullable`1<Status>>> HttpResponseTcs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public void Dispose() { }

	[CompilerGenerated]
	public TaskCompletionSource<ValueTuple`2<HttpResponseMessage, Nullable`1<Status>>> get_HttpResponseTcs() { }

}

