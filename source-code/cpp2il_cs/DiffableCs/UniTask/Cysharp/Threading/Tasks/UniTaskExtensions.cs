namespace Cysharp.Threading.Tasks;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class UniTaskExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action<Task, Object> <>9__1_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object> <>9__16_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal void <AsUniTask>b__1_0(Task x, object state) { }

		internal void <Forget>b__16_0(object state) { }

	}

	[CompilerGenerated]
	private sealed class <>c__0
	{
		[Nullable(0)]
		public static readonly <>c__0<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Action<Task`1<T>, Object> <>9__0_0; //Field offset: 0x0

		private static <>c__0`1() { }

		public <>c__0`1() { }

		[NullableContext(0)]
		internal void <AsUniTask>b__0_0(Task<T> x, object state) { }

	}

	[CompilerGenerated]
	private sealed class <>c__19
	{
		[Nullable(0)]
		public static readonly <>c__19<T> <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object> <>9__19_0; //Field offset: 0x0

		private static <>c__19`1() { }

		public <>c__19`1() { }

		internal void <Forget>b__19_0(object state) { }

	}

	[CompilerGenerated]
	private sealed class <>c__2
	{
		[Nullable(0)]
		public static readonly <>c__2<T> <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object> <>9__2_0; //Field offset: 0x0

		private static <>c__2`1() { }

		public <>c__2`1() { }

		internal void <AsTask>b__2_0(object state) { }

	}

	[CompilerGenerated]
	private struct <ContinueWith>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public Action<T> continuationFunction; //Field offset: 0x0
		[Nullable(0)]
		public UniTask<T> task; //Field offset: 0x0
		[Nullable(0)]
		private Action<T> <>7__wrap1; //Field offset: 0x0
		[Nullable(0)]
		private Awaiter<T> <>u__1; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ContinueWith>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x0
		[Nullable(0)]
		public Func<T, UniTask> continuationFunction; //Field offset: 0x0
		[Nullable(0)]
		public UniTask<T> task; //Field offset: 0x0
		[Nullable(0)]
		private Func<T, UniTask> <>7__wrap1; //Field offset: 0x0
		[Nullable(0)]
		private Awaiter<T> <>u__1; //Field offset: 0x0
		private Awaiter <>u__2; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ContinueWith>d__26 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public UniTask task; //Field offset: 0x18
		[Nullable(0)]
		public Action continuationFunction; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <TimeoutWithoutException>d__14 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		[Nullable(0)]
		public AsyncUniTaskMethodBuilder<Boolean> <>t__builder; //Field offset: 0x8
		public TimeSpan timeout; //Field offset: 0x20
		public DelayType delayType; //Field offset: 0x28
		public PlayerLoopTiming timeoutCheckTiming; //Field offset: 0x2C
		public UniTask task; //Field offset: 0x30
		[Nullable(0)]
		public CancellationTokenSource taskCancellationTokenSource; //Field offset: 0x40
		[Nullable(0)]
		private CancellationTokenSource <delayCancellationTokenSource>5__2; //Field offset: 0x48
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"winArgumentIndex", "result1", "result2"})]
		private Awaiter<ValueTuple<Int32, Boolean, Boolean>> <>u__1; //Field offset: 0x50

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	private sealed class AttachExternalCancellationSource : IUniTaskSource, IValueTaskSource
	{
		[CompilerGenerated]
		private struct <RunTask>d__5 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
			public UniTask task; //Field offset: 0x10
			public AttachExternalCancellationSource <>4__this; //Field offset: 0x20
			private Awaiter <>u__1; //Field offset: 0x28

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		[Nullable(1)]
		private static readonly Action<Object> cancellationCallbackDelegate; //Field offset: 0x0
		private CancellationToken cancellationToken; //Field offset: 0x10
		private CancellationTokenRegistration tokenRegistration; //Field offset: 0x18
		private UniTaskCompletionSourceCore<AsyncUnit> core; //Field offset: 0x30

		private static AttachExternalCancellationSource() { }

		public AttachExternalCancellationSource(UniTask task, CancellationToken cancellationToken) { }

		[NullableContext(1)]
		private static void CancellationCallback(object state) { }

		public override void GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		[NullableContext(1)]
		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		[AsyncStateMachine(typeof(<RunTask>d__5))]
		private UniTaskVoid RunTask(UniTask task) { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	[Nullable(0)]
	private sealed class AttachExternalCancellationSource : IUniTaskSource<T>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T>
	{
		[CompilerGenerated]
		private struct <RunTask>d__5 : IAsyncStateMachine
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public UniTask<T> task; //Field offset: 0x0
			[Nullable(0)]
			public AttachExternalCancellationSource<T> <>4__this; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			private Awaiter<T> <>u__1; //Field offset: 0x0

			private override void MoveNext() { }

			[DebuggerHidden]
			private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}

		private static readonly Action<Object> cancellationCallbackDelegate; //Field offset: 0x0
		private CancellationToken cancellationToken; //Field offset: 0x0
		private CancellationTokenRegistration tokenRegistration; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private UniTaskCompletionSourceCore<T> core; //Field offset: 0x0

		private static AttachExternalCancellationSource`1() { }

		public AttachExternalCancellationSource`1(UniTask<T> task, CancellationToken cancellationToken) { }

		private static void CancellationCallback(object state) { }

		private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		public override T GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		[AsyncStateMachine(typeof(<RunTask>d__5))]
		private UniTaskVoid RunTask(UniTask<T> task) { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}


	[Extension]
	public static Task<T> AsTask(UniTask<T> task) { }

	[Extension]
	public static UniTask<T> AsUniTask(Task<T> task, bool useCurrentSynchronizationContext = true) { }

	[Extension]
	public static UniTask AsUniTask(Task task, bool useCurrentSynchronizationContext = true) { }

	[Extension]
	public static UniTask AttachExternalCancellation(UniTask task, CancellationToken cancellationToken) { }

	[Extension]
	[NullableContext(2)]
	public static UniTask<T> AttachExternalCancellation(UniTask<T> task, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<ContinueWith>d__22`1))]
	[Extension]
	public static UniTask ContinueWith(UniTask<T> task, Action<T> continuationFunction) { }

	[AsyncStateMachine(typeof(<ContinueWith>d__23`1))]
	[Extension]
	public static UniTask ContinueWith(UniTask<T> task, Func<T, UniTask> continuationFunction) { }

	[AsyncStateMachine(typeof(<ContinueWith>d__26))]
	[Extension]
	public static UniTask ContinueWith(UniTask task, Action continuationFunction) { }

	[Extension]
	public static void Forget(UniTask task) { }

	[Extension]
	[NullableContext(2)]
	public static void Forget(UniTask<T> task) { }

	[AsyncStateMachine(typeof(<TimeoutWithoutException>d__14))]
	[Extension]
	[NullableContext(0)]
	public static UniTask<Boolean> TimeoutWithoutException(UniTask task, TimeSpan timeout, DelayType delayType = 0, PlayerLoopTiming timeoutCheckTiming = 8, CancellationTokenSource taskCancellationTokenSource = null) { }

}

