namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class TcpPing : IPing
{
	[CompilerGenerated]
	private struct <IsAvailableAsync>d__4 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public TcpPing <>4__this; //Field offset: 0x20
		[Nullable(0)]
		private TcpClient <tcpClient>5__2; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private string <hostToCheck>P; //Field offset: 0x10
	[CompilerGenerated]
	private int <portToCheck>P; //Field offset: 0x18
	private readonly Ping _ping; //Field offset: 0x20

	public TcpPing(string hostToCheck, int portToCheck = 443) { }

	[AsyncStateMachine(typeof(<IsAvailableAsync>d__4))]
	public override Task<Boolean> IsAvailableAsync(CancellationToken cancellationToken) { }

}

