namespace Grpc.Net.Client.Internal;

[Nullable(0)]
[NullableContext(1)]
internal static class GrpcProtocolConstants
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, ICompressionProvider>, String> <>9__25_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <GetMessageAcceptEncoding>b__25_0(KeyValuePair<String, ICompressionProvider> p) { }

	}

	[CompilerGenerated]
	private sealed class <GetDebugEnumerator>d__26 : IEnumerator<KeyValuePair`2<String, Object>>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private KeyValuePair<String, Object> <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public ChannelBase channel; //Field offset: 0x28
		[Nullable(0)]
		public IMethod method; //Field offset: 0x30
		[Nullable(0)]
		public object request; //Field offset: 0x38

		private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 12
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 92
		}

		[DebuggerHidden]
		public <GetDebugEnumerator>d__26(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override KeyValuePair<String, Object> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_Current() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	public static readonly Version Http2Version; //Field offset: 0x0
	internal static readonly MediaTypeHeaderValue GrpcContentTypeHeaderValue; //Field offset: 0x8
	internal static readonly Dictionary<String, ICompressionProvider> DefaultCompressionProviders; //Field offset: 0x10
	internal static readonly string DefaultMessageAcceptEncodingValue; //Field offset: 0x18
	internal static readonly string UserAgentHeader; //Field offset: 0x20
	internal static readonly string UserAgentHeaderValue; //Field offset: 0x28
	internal static readonly string TEHeader; //Field offset: 0x30
	internal static readonly string TEHeaderValue; //Field offset: 0x38
	internal static readonly Status DeadlineExceededStatus; //Field offset: 0x40
	internal static readonly Status ThrottledStatus; //Field offset: 0x58

	private static GrpcProtocolConstants() { }

	[NullableContext(2)]
	internal static Status CreateClientCanceledStatus(Exception exception) { }

	[NullableContext(2)]
	internal static Status CreateDisposeCanceledStatus(Exception exception) { }

	[IteratorStateMachine(typeof(<GetDebugEnumerator>d__26))]
	public static IEnumerator<KeyValuePair`2<String, Object>> GetDebugEnumerator(ChannelBase channel, IMethod method, object request) { }

	internal static string GetMessageAcceptEncoding(Dictionary<String, ICompressionProvider> compressionProviders) { }

}

