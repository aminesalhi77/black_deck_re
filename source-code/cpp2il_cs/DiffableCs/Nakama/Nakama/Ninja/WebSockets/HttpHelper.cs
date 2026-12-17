namespace Nakama.Ninja.WebSockets;

public class HttpHelper
{
	[CompilerGenerated]
	private struct <ReadHttpHeaderAsync>d__3 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<String> <>t__builder; //Field offset: 0x8
		public Stream stream; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private int <length>5__2; //Field offset: 0x30
		private Byte[] <buffer>5__3; //Field offset: 0x38
		private int <offset>5__4; //Field offset: 0x40
		private TaskAwaiter<Int32> <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public static string ComputeSocketAcceptString(string secWebSocketKey) { }

	[AsyncStateMachine(typeof(<ReadHttpHeaderAsync>d__3))]
	public static Task<String> ReadHttpHeaderAsync(Stream stream, CancellationToken token) { }

	public static string ReadHttpResponseCode(string response) { }

}

