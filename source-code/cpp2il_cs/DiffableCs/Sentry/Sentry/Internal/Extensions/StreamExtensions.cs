namespace Sentry.Internal.Extensions;

[Extension]
[Nullable(0)]
[NullableContext(1)]
internal static class StreamExtensions
{
	[CompilerGenerated]
	private struct <ReadByteChunkAsync>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Byte[]> <>t__builder; //Field offset: 0x8
		public int expectedLength; //Field offset: 0x20
		[Nullable(0)]
		public Stream stream; //Field offset: 0x28
		public CancellationToken cancellationToken; //Field offset: 0x30
		[Nullable(0)]
		private PooledBuffer<Byte> <buffer>5__2; //Field offset: 0x38
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x40

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ReadLineAsync>d__0 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Byte[]> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Stream stream; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private PooledBuffer<Byte> <buffer>5__2; //Field offset: 0x30
		[Nullable(0)]
		private MemoryStream <result>5__3; //Field offset: 0x38
		private int <overreach>5__4; //Field offset: 0x40
		private bool <found>5__5; //Field offset: 0x44
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <SkipNewlinesAsync>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Stream stream; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		[Nullable(0)]
		private PooledBuffer<Byte> <buffer>5__2; //Field offset: 0x30
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Int32> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly Byte[] NewlineBuffer; //Field offset: 0x0

	private static StreamExtensions() { }

	[Extension]
	[NullableContext(2)]
	public static bool IsFileStream(Stream stream) { }

	[AsyncStateMachine(typeof(<ReadByteChunkAsync>d__2))]
	[Extension]
	public static Task<Byte[]> ReadByteChunkAsync(Stream stream, int expectedLength, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<ReadLineAsync>d__0))]
	[Extension]
	public static Task<Byte[]> ReadLineAsync(Stream stream, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<SkipNewlinesAsync>d__1))]
	[Extension]
	public static Task SkipNewlinesAsync(Stream stream, CancellationToken cancellationToken = null) { }

	[Extension]
	public static Nullable<Int64> TryGetLength(Stream stream) { }

	[Extension]
	public static void WriteNewline(Stream stream) { }

	[Extension]
	public static Task WriteNewlineAsync(Stream stream, CancellationToken cancellationToken = null) { }

}

