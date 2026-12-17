namespace Grpc.Net.Client.Internal;

[DebuggerDisplay("{DebuggerToString(),nq}")]
[DebuggerTypeProxy(typeof(HttpContentClientStreamWriterDebugView))]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal sealed class HttpContentClientStreamWriter : ClientStreamWriterBase<TRequest>
{
	[Nullable(0)]
	[NullableContext(2)]
	private sealed class HttpContentClientStreamWriterDebugView
	{

	}

	[CompilerGenerated]
	private readonly TaskCompletionSource<Stream> <WriteStreamTcs>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly TaskCompletionSource<Boolean> <CompleteTcs>k__BackingField; //Field offset: 0x0

	public TaskCompletionSource<Boolean> CompleteTcs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TaskCompletionSource<Stream> WriteStreamTcs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[CompilerGenerated]
	public TaskCompletionSource<Boolean> get_CompleteTcs() { }

	[CompilerGenerated]
	public TaskCompletionSource<Stream> get_WriteStreamTcs() { }

}

