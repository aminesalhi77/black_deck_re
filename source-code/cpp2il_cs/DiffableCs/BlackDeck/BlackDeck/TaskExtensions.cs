namespace BlackDeck;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class TaskExtensions
{
	[CompilerGenerated]
	private sealed class <WhenEach>d__2 : IAsyncEnumerable<WhenEachResult`1<T>>, IAsyncEnumerator<WhenEachResult`1<T>>, IAsyncDisposable, IValueTaskSource<Boolean>, IValueTaskSource, IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncIteratorMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public ManualResetValueTaskSourceCore<Boolean> <>v__promiseOfValueOrEnd; //Field offset: 0x0
		[Nullable(0)]
		private WhenEachResult<T> <>2__current; //Field offset: 0x0
		private bool <>w__disposeMode; //Field offset: 0x0
		[Nullable(0)]
		private CancellationTokenSource <>x__combinedTokens; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		private IEnumerable<Task`1<T>> tasks; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public IEnumerable<Task`1<T>> <>3__tasks; //Field offset: 0x0
		private CancellationToken cancellationToken; //Field offset: 0x0
		public CancellationToken <>3__cancellationToken; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		private List<Task`1<T>> <pending>5__2; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredTaskAwaiter<Task<T>> <>u__1; //Field offset: 0x0
		[Nullable(0)]
		private ConfiguredTaskAwaiter<T> <>u__2; //Field offset: 0x0

		private override WhenEachResult<T> System.Collections.Generic.IAsyncEnumerator<BlackDeck.WhenEachResult<T>>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 12
		}

		[DebuggerHidden]
		public <WhenEach>d__2`1(int <>1__state) { }

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		[DebuggerHidden]
		private override IAsyncEnumerator<WhenEachResult`1<T>> System.Collections.Generic.IAsyncEnumerable<BlackDeck.WhenEachResult<T>>.GetAsyncEnumerator(CancellationToken cancellationToken) { }

		[DebuggerHidden]
		private override WhenEachResult<T> System.Collections.Generic.IAsyncEnumerator<BlackDeck.WhenEachResult<T>>.get_Current() { }

		[DebuggerHidden]
		private override ValueTask<Boolean> System.Collections.Generic.IAsyncEnumerator<BlackDeck.WhenEachResult<T>>.MoveNextAsync() { }

		[DebuggerHidden]
		private override ValueTask System.IAsyncDisposable.DisposeAsync() { }

		[DebuggerHidden]
		private override void System.Threading.Tasks.Sources.IValueTaskSource.GetResult(short token) { }

		[DebuggerHidden]
		private override ValueTaskSourceStatus System.Threading.Tasks.Sources.IValueTaskSource.GetStatus(short token) { }

		[DebuggerHidden]
		private override void System.Threading.Tasks.Sources.IValueTaskSource.OnCompleted(Action<Object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

		[DebuggerHidden]
		private override bool System.Threading.Tasks.Sources.IValueTaskSource<System.Boolean>.GetResult(short token) { }

		[DebuggerHidden]
		private override ValueTaskSourceStatus System.Threading.Tasks.Sources.IValueTaskSource<System.Boolean>.GetStatus(short token) { }

		[DebuggerHidden]
		private override void System.Threading.Tasks.Sources.IValueTaskSource<System.Boolean>.OnCompleted(Action<Object> continuation, object state, short token, ValueTaskSourceOnCompletedFlags flags) { }

	}


	[Extension]
	public static void Forget(Task task) { }

	public static IAsyncEnumerable<WhenEachResult`1<T>> WhenEach(Task<T>[] tasks) { }

	[AsyncIteratorStateMachine(typeof(<WhenEach>d__2`1))]
	public static IAsyncEnumerable<WhenEachResult`1<T>> WhenEach(IEnumerable<Task`1<T>> tasks, CancellationToken cancellationToken = null) { }

}

