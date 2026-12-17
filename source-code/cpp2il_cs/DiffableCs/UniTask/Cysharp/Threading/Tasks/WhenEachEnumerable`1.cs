namespace Cysharp.Threading.Tasks;

internal sealed class WhenEachEnumerable : IUniTaskAsyncEnumerable<WhenEachResult`1<T>>
{
	private sealed class Enumerator : IUniTaskAsyncEnumerator<WhenEachResult`1<T>>, IUniTaskAsyncDisposable
	{
		[CompilerGenerated]
		private struct <DisposeAsync>d__12 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x0
			public Enumerator<T> <>4__this; //Field offset: 0x0
			private Awaiter <>u__1; //Field offset: 0x0

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[CompilerGenerated]
		private struct <RunWhenEachTask>d__11 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public UniTask<T> task; //Field offset: 0x0
			public Enumerator<T> self; //Field offset: 0x0
			public int length; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			private Awaiter<T> <>u__1; //Field offset: 0x0

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
		private readonly IEnumerable<UniTask`1<T>> source; //Field offset: 0x0
		private CancellationToken cancellationToken; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
		private Channel<WhenEachResult`1<T>> channel; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
		private IUniTaskAsyncEnumerator<WhenEachResult`1<T>> channelEnumerator; //Field offset: 0x0
		private int completeCount; //Field offset: 0x0
		private WhenEachState state; //Field offset: 0x0

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public override WhenEachResult<T> Current
		{
			 get { } //Length: 136
		}

		public Enumerator(IEnumerable<UniTask`1<T>> source, CancellationToken cancellationToken) { }

		private static void ConsumeAll(Enumerator<T> self, UniTask<T>[] array, int length) { }

		[AsyncStateMachine(typeof(<DisposeAsync>d__12))]
		public override UniTask DisposeAsync() { }

		public override WhenEachResult<T> get_Current() { }

		public override UniTask<Boolean> MoveNextAsync() { }

		[AsyncStateMachine(typeof(<RunWhenEachTask>d__11))]
		private static UniTaskVoid RunWhenEachTask(Enumerator<T> self, UniTask<T> task, int length) { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	private IEnumerable<UniTask`1<T>> source; //Field offset: 0x0

	public WhenEachEnumerable`1(IEnumerable<UniTask`1<T>> source) { }

	public override IUniTaskAsyncEnumerator<WhenEachResult`1<T>> GetAsyncEnumerator(CancellationToken cancellationToken = null) { }

}

