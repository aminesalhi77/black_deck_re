namespace BlackDeck;

public static class AddressableUtils
{
	[CompilerGenerated]
	private struct <ClearDependencyCache>d__1 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public string key; //Field offset: 0x18
		public string cacheKey; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private string <playerPrefsKey>5__2; //Field offset: 0x30
		private Awaiter<Boolean> <>u__1; //Field offset: 0x38

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ClearDependencyCache>d__2 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public string key; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private AsyncOperationHandle<Boolean> <asyncOperationClearCache>5__2; //Field offset: 0x30
		private Awaiter <>u__1; //Field offset: 0x48

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Nullable(1)]
	public static string EDITOR_BUNDLE_NAME; //Field offset: 0x0

	private static AddressableUtils() { }

	[AsyncStateMachine(typeof(<ClearDependencyCache>d__2))]
	public static UniTask<Boolean> ClearDependencyCache(string key, CancellationToken token) { }

	[AsyncStateMachine(typeof(<ClearDependencyCache>d__1))]
	[NullableContext(1)]
	public static UniTask ClearDependencyCache(string key, string cacheKey, CancellationToken token) { }

}

