namespace Sentry.Internal;

internal class SentryLock : IDisposable
{
	[CompilerGenerated]
	private struct <AcquireAsync>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<IDisposable> <>t__builder; //Field offset: 0x8
		public SentryLock <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(1)]
	private readonly Signal _signal; //Field offset: 0x10

	public SentryLock() { }

	[AsyncStateMachine(typeof(<AcquireAsync>d__2))]
	[NullableContext(1)]
	public Task<IDisposable> AcquireAsync(CancellationToken cancellationToken = null) { }

	public override void Dispose() { }

}

