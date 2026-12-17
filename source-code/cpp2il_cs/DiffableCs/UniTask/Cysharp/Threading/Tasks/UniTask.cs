namespace Cysharp.Threading.Tasks;

[AsyncMethodBuilder(typeof(AsyncUniTaskMethodBuilder))]
[IsReadOnly]
public struct UniTask
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal UniTask <.cctor>b__202_0() { }

	}

	[CompilerGenerated]
	private struct <RunOnThreadPool>d__103 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder<T> <>t__builder; //Field offset: 0x0
		public CancellationToken cancellationToken; //Field offset: 0x0
		public bool configureAwait; //Field offset: 0x0
		public Func<UniTask`1<T>> func; //Field offset: 0x0
		private Awaiter <>u__1; //Field offset: 0x0
		private object <>7__wrap1; //Field offset: 0x0
		private int <>7__wrap2; //Field offset: 0x0
		private T <>7__wrap3; //Field offset: 0x0
		private Awaiter<T> <>u__2; //Field offset: 0x0
		private Awaiter <>u__3; //Field offset: 0x0

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <RunOnThreadPool>d__98 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken cancellationToken; //Field offset: 0x18
		public bool configureAwait; //Field offset: 0x20
		public Action action; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30
		private object <>7__wrap1; //Field offset: 0x38
		private int <>7__wrap2; //Field offset: 0x40
		private Awaiter <>u__2; //Field offset: 0x44

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[IsReadOnly]
	internal struct Awaiter : ICriticalNotifyCompletion
	{
		private readonly UniTask task; //Field offset: 0x0

		public bool IsCompleted
		{
			[DebuggerHidden]
			 get { } //Length: 240
		}

		[DebuggerHidden]
		public Awaiter(in UniTask task) { }

		[DebuggerHidden]
		public bool get_IsCompleted() { }

		[DebuggerHidden]
		public void GetResult() { }

		[DebuggerHidden]
		[NullableContext(1)]
		public void SourceOnCompleted(Action<Object> continuation, object state) { }

		[DebuggerHidden]
		[NullableContext(1)]
		public override void UnsafeOnCompleted(Action continuation) { }

	}

	private sealed class CanceledResultSource : IUniTaskSource, IValueTaskSource
	{
		private readonly CancellationToken cancellationToken; //Field offset: 0x10

		public CanceledResultSource(CancellationToken cancellationToken) { }

		public override void GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		[NullableContext(1)]
		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class CanceledResultSource : IUniTaskSource<T>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T>
	{
		private readonly CancellationToken cancellationToken; //Field offset: 0x0

		public CanceledResultSource`1(CancellationToken cancellationToken) { }

		private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		[NullableContext(1)]
		public override T GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		[NullableContext(1)]
		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	private static class CanceledUniTaskCache
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static readonly UniTask<T> Task; //Field offset: 0x0

		private static CanceledUniTaskCache`1() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	private sealed class DelayIgnoreTimeScalePromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<DelayIgnoreTimeScalePromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			[Nullable(0)]
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__13_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

			internal void <Create>b__13_0(object state) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private static TaskPool<DelayIgnoreTimeScalePromise> pool; //Field offset: 0x0
		private DelayIgnoreTimeScalePromise nextNode; //Field offset: 0x10
		private float delayFrameTimeSpan; //Field offset: 0x18
		private float elapsed; //Field offset: 0x1C
		private int initialFrame; //Field offset: 0x20
		private CancellationToken cancellationToken; //Field offset: 0x28
		private CancellationTokenRegistration cancellationTokenRegistration; //Field offset: 0x30
		private bool cancelImmediately; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private UniTaskCompletionSourceCore<Object> core; //Field offset: 0x50

		public override DelayIgnoreTimeScalePromise NextNode
		{
			 get { } //Length: 8
		}

		private static DelayIgnoreTimeScalePromise() { }

		private DelayIgnoreTimeScalePromise() { }

		public static IUniTaskSource Create(TimeSpan delayFrameTimeSpan, PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token) { }

		public override DelayIgnoreTimeScalePromise get_NextNode() { }

		public override void GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override bool MoveNext() { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	private sealed class DelayPromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<DelayPromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			[Nullable(0)]
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__13_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

			internal void <Create>b__13_0(object state) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private static TaskPool<DelayPromise> pool; //Field offset: 0x0
		private DelayPromise nextNode; //Field offset: 0x10
		private int initialFrame; //Field offset: 0x18
		private float delayTimeSpan; //Field offset: 0x1C
		private float elapsed; //Field offset: 0x20
		private CancellationToken cancellationToken; //Field offset: 0x28
		private CancellationTokenRegistration cancellationTokenRegistration; //Field offset: 0x30
		private bool cancelImmediately; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private UniTaskCompletionSourceCore<Object> core; //Field offset: 0x50

		public override DelayPromise NextNode
		{
			 get { } //Length: 8
		}

		private static DelayPromise() { }

		private DelayPromise() { }

		public static IUniTaskSource Create(TimeSpan delayTimeSpan, PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token) { }

		public override DelayPromise get_NextNode() { }

		public override void GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override bool MoveNext() { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class DelayRealtimePromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<DelayRealtimePromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__12_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

			[NullableContext(1)]
			internal void <Create>b__12_0(object state) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private static TaskPool<DelayRealtimePromise> pool; //Field offset: 0x0
		[Nullable(1)]
		private DelayRealtimePromise nextNode; //Field offset: 0x10
		private long delayTimeSpanTicks; //Field offset: 0x18
		private ValueStopwatch stopwatch; //Field offset: 0x20
		private CancellationToken cancellationToken; //Field offset: 0x28
		private CancellationTokenRegistration cancellationTokenRegistration; //Field offset: 0x30
		private bool cancelImmediately; //Field offset: 0x48
		private UniTaskCompletionSourceCore<AsyncUnit> core; //Field offset: 0x50

		[Nullable(1)]
		public override DelayRealtimePromise NextNode
		{
			[NullableContext(1)]
			 get { } //Length: 8
		}

		private static DelayRealtimePromise() { }

		private DelayRealtimePromise() { }

		[NullableContext(1)]
		public static IUniTaskSource Create(TimeSpan delayTimeSpan, PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token) { }

		[NullableContext(1)]
		public override DelayRealtimePromise get_NextNode() { }

		public override void GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override bool MoveNext() { }

		[NullableContext(1)]
		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class ExceptionResultSource : IUniTaskSource, IValueTaskSource
	{
		[Nullable(1)]
		private readonly ExceptionDispatchInfo exception; //Field offset: 0x10
		private bool calledGet; //Field offset: 0x18

		[NullableContext(1)]
		public ExceptionResultSource(Exception exception) { }

		protected virtual void Finalize() { }

		public override void GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		[NullableContext(1)]
		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	private sealed class ExceptionResultSource : IUniTaskSource<T>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T>
	{
		private readonly ExceptionDispatchInfo exception; //Field offset: 0x0
		private bool calledGet; //Field offset: 0x0

		public ExceptionResultSource`1(Exception exception) { }

		private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		protected virtual void Finalize() { }

		public override T GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class IsCanceledSource : IUniTaskSource<Boolean>, IUniTaskSource, IValueTaskSource, IValueTaskSource<Boolean>
	{
		[Nullable(1)]
		private readonly IUniTaskSource source; //Field offset: 0x10

		[NullableContext(1)]
		public IsCanceledSource(IUniTaskSource source) { }

		private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		public override bool GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		[NullableContext(1)]
		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class NextFramePromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<NextFramePromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__11_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

			[NullableContext(1)]
			internal void <Create>b__11_0(object state) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private static TaskPool<NextFramePromise> pool; //Field offset: 0x0
		[Nullable(1)]
		private NextFramePromise nextNode; //Field offset: 0x10
		private int frameCount; //Field offset: 0x18
		private UniTaskCompletionSourceCore<AsyncUnit> core; //Field offset: 0x20
		private CancellationToken cancellationToken; //Field offset: 0x48
		private CancellationTokenRegistration cancellationTokenRegistration; //Field offset: 0x50
		private bool cancelImmediately; //Field offset: 0x68

		[Nullable(1)]
		public override NextFramePromise NextNode
		{
			[NullableContext(1)]
			 get { } //Length: 8
		}

		private static NextFramePromise() { }

		private NextFramePromise() { }

		[NullableContext(1)]
		public static IUniTaskSource Create(PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token) { }

		[NullableContext(1)]
		public override NextFramePromise get_NextNode() { }

		public override void GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override bool MoveNext() { }

		[NullableContext(1)]
		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	private sealed class WaitForEndOfFramePromise : IUniTaskSource, IValueTaskSource, ITaskPoolNode<WaitForEndOfFramePromise>, IEnumerator
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			[Nullable(0)]
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__10_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

			internal void <Create>b__10_0(object state) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private static TaskPool<WaitForEndOfFramePromise> pool; //Field offset: 0x0
		private static readonly WaitForEndOfFrame waitForEndOfFrameYieldInstruction; //Field offset: 0x10
		private WaitForEndOfFramePromise nextNode; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private UniTaskCompletionSourceCore<Object> core; //Field offset: 0x18
		private CancellationToken cancellationToken; //Field offset: 0x40
		private CancellationTokenRegistration cancellationTokenRegistration; //Field offset: 0x48
		private bool cancelImmediately; //Field offset: 0x60
		private bool isFirst; //Field offset: 0x61

		public override WaitForEndOfFramePromise NextNode
		{
			 get { } //Length: 8
		}

		private override object System.Collections.IEnumerator.Current
		{
			private get { } //Length: 88
		}

		private static WaitForEndOfFramePromise() { }

		private WaitForEndOfFramePromise() { }

		public static IUniTaskSource Create(MonoBehaviour coroutineRunner, CancellationToken cancellationToken, bool cancelImmediately, out short token) { }

		public override WaitForEndOfFramePromise get_NextNode() { }

		public override void GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		public override void Reset() { }

		private override object System.Collections.IEnumerator.get_Current() { }

		private override bool System.Collections.IEnumerator.MoveNext() { }

		private bool TryReturn() { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	private sealed class WaitUntilPromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<WaitUntilPromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			[Nullable(0)]
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__11_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

			internal void <Create>b__11_0(object state) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private static TaskPool<WaitUntilPromise> pool; //Field offset: 0x0
		private WaitUntilPromise nextNode; //Field offset: 0x10
		private Func<Boolean> predicate; //Field offset: 0x18
		private CancellationToken cancellationToken; //Field offset: 0x20
		private CancellationTokenRegistration cancellationTokenRegistration; //Field offset: 0x28
		private bool cancelImmediately; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private UniTaskCompletionSourceCore<Object> core; //Field offset: 0x48

		public override WaitUntilPromise NextNode
		{
			 get { } //Length: 8
		}

		private static WaitUntilPromise() { }

		private WaitUntilPromise() { }

		public static IUniTaskSource Create(Func<Boolean> predicate, PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token) { }

		public override WaitUntilPromise get_NextNode() { }

		public override void GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override bool MoveNext() { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	private sealed class WaitWhilePromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<WaitWhilePromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			[Nullable(0)]
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__11_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

			internal void <Create>b__11_0(object state) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private static TaskPool<WaitWhilePromise> pool; //Field offset: 0x0
		private WaitWhilePromise nextNode; //Field offset: 0x10
		private Func<Boolean> predicate; //Field offset: 0x18
		private CancellationToken cancellationToken; //Field offset: 0x20
		private CancellationTokenRegistration cancellationTokenRegistration; //Field offset: 0x28
		private bool cancelImmediately; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private UniTaskCompletionSourceCore<Object> core; //Field offset: 0x48

		public override WaitWhilePromise NextNode
		{
			 get { } //Length: 8
		}

		private static WaitWhilePromise() { }

		private WaitWhilePromise() { }

		public static IUniTaskSource Create(Func<Boolean> predicate, PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token) { }

		public override WaitWhilePromise get_NextNode() { }

		public override void GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override bool MoveNext() { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class WhenAllPromise : IUniTaskSource, IValueTaskSource
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__3_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			[NullableContext(1)]
			internal void <.ctor>b__3_0(object state) { }

		}

		private int completeCount; //Field offset: 0x10
		private int tasksLength; //Field offset: 0x14
		private UniTaskCompletionSourceCore<AsyncUnit> core; //Field offset: 0x18

		[NullableContext(1)]
		public WhenAllPromise(UniTask[] tasks, int tasksLength) { }

		public override void GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		[NullableContext(1)]
		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		[NullableContext(1)]
		private static void TryInvokeContinuation(WhenAllPromise self, in Awaiter awaiter) { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	private sealed class WhenAllPromise : IUniTaskSource<T[]>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T[]>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			[Nullable(0)]
			public static readonly <>c<T> <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__3_0; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal void <.ctor>b__3_0(object state) { }

		}

		private T[] result; //Field offset: 0x0
		private int completeCount; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		private UniTaskCompletionSourceCore<T[]> core; //Field offset: 0x0

		public WhenAllPromise`1(UniTask<T>[] tasks, int tasksLength) { }

		private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		public override T[] GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private static void TryInvokeContinuation(WhenAllPromise<T> self, in Awaiter<T> awaiter, int i) { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class WhenAllPromise : IUniTaskSource<ValueTuple`3<T1, T2, T3>>, IUniTaskSource, IValueTaskSource, IValueTaskSource<ValueTuple`3<T1, T2, T3>>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<T1, T2, T3> <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__5_0; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__5_1; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__5_2; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			[NullableContext(1)]
			internal void <.ctor>b__5_0(object state) { }

			[NullableContext(1)]
			internal void <.ctor>b__5_1(object state) { }

			[NullableContext(1)]
			internal void <.ctor>b__5_2(object state) { }

		}

		private T1 t1; //Field offset: 0x0
		private T2 t2; //Field offset: 0x0
		private T3 t3; //Field offset: 0x0
		private int completedCount; //Field offset: 0x0
		private UniTaskCompletionSourceCore<ValueTuple`3<T1, T2, T3>> core; //Field offset: 0x0

		public WhenAllPromise`3(UniTask<T1> task1, UniTask<T2> task2, UniTask<T3> task3) { }

		private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		public override ValueTuple<T1, T2, T3> GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private static void TryInvokeContinuationT1(WhenAllPromise<T1, T2, T3> self, in Awaiter<T1> awaiter) { }

		private static void TryInvokeContinuationT2(WhenAllPromise<T1, T2, T3> self, in Awaiter<T2> awaiter) { }

		private static void TryInvokeContinuationT3(WhenAllPromise<T1, T2, T3> self, in Awaiter<T3> awaiter) { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	private sealed class WhenAnyPromise : IUniTaskSource<ValueTuple`3<Int32, T1, T2>>, IUniTaskSource, IValueTaskSource, IValueTaskSource<ValueTuple`3<Int32, T1, T2>>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c<T1, T2> <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__2_0; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__2_1; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			[NullableContext(1)]
			internal void <.ctor>b__2_0(object state) { }

			[NullableContext(1)]
			internal void <.ctor>b__2_1(object state) { }

		}

		private int completedCount; //Field offset: 0x0
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {null, "result1", "result2"})]
		private UniTaskCompletionSourceCore<ValueTuple`3<Int32, T1, T2>> core; //Field offset: 0x0

		public WhenAnyPromise`2(UniTask<T1> task1, UniTask<T2> task2) { }

		private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		public override ValueTuple<Int32, T1, T2> GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private static void TryInvokeContinuationT1(WhenAnyPromise<T1, T2> self, in Awaiter<T1> awaiter) { }

		private static void TryInvokeContinuationT2(WhenAnyPromise<T1, T2> self, in Awaiter<T2> awaiter) { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	[Nullable(0)]
	[NullableContext(1)]
	private sealed class YieldPromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<YieldPromise>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			[Nullable(0)]
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__10_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

			internal void <Create>b__10_0(object state) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private static TaskPool<YieldPromise> pool; //Field offset: 0x0
		private YieldPromise nextNode; //Field offset: 0x10
		private CancellationToken cancellationToken; //Field offset: 0x18
		private CancellationTokenRegistration cancellationTokenRegistration; //Field offset: 0x20
		private bool cancelImmediately; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private UniTaskCompletionSourceCore<Object> core; //Field offset: 0x40

		public override YieldPromise NextNode
		{
			 get { } //Length: 8
		}

		private static YieldPromise() { }

		private YieldPromise() { }

		public static IUniTaskSource Create(PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token) { }

		public override YieldPromise get_NextNode() { }

		public override void GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override bool MoveNext() { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	private static readonly UniTask CanceledUniTask; //Field offset: 0x0
	public static readonly UniTask CompletedTask; //Field offset: 0x10
	[Nullable(1)]
	private readonly IUniTaskSource source; //Field offset: 0x0
	private readonly short token; //Field offset: 0x8

	public UniTaskStatus Status
	{
		[DebuggerHidden]
		 get { } //Length: 180
	}

	private static UniTask() { }

	[DebuggerHidden]
	[NullableContext(1)]
	public UniTask(IUniTaskSource source, short token) { }

	public static UniTask Delay(TimeSpan delayTimeSpan, DelayType delayType, PlayerLoopTiming delayTiming = 8, CancellationToken cancellationToken = null, bool cancelImmediately = false) { }

	public static UniTask Delay(int millisecondsDelay, DelayType delayType, PlayerLoopTiming delayTiming = 8, CancellationToken cancellationToken = null, bool cancelImmediately = false) { }

	public static UniTask Delay(TimeSpan delayTimeSpan, bool ignoreTimeScale = false, PlayerLoopTiming delayTiming = 8, CancellationToken cancellationToken = null, bool cancelImmediately = false) { }

	public static UniTask Delay(int millisecondsDelay, bool ignoreTimeScale = false, PlayerLoopTiming delayTiming = 8, CancellationToken cancellationToken = null, bool cancelImmediately = false) { }

	[NullableContext(2)]
	public static UniTask<T> FromCanceled(CancellationToken cancellationToken = null) { }

	public static UniTask FromCanceled(CancellationToken cancellationToken = null) { }

	[NullableContext(1)]
	public static UniTask<T> FromException(Exception ex) { }

	[NullableContext(1)]
	public static UniTask FromException(Exception ex) { }

	[NullableContext(1)]
	public static UniTask<T> FromResult(T value) { }

	[DebuggerHidden]
	public UniTaskStatus get_Status() { }

	[DebuggerHidden]
	public Awaiter GetAwaiter() { }

	public static UniTask NextFrame() { }

	public static UniTask NextFrame(CancellationToken cancellationToken, bool cancelImmediately = false) { }

	[AsyncStateMachine(typeof(<RunOnThreadPool>d__98))]
	[NullableContext(1)]
	public static UniTask RunOnThreadPool(Action action, bool configureAwait = true, CancellationToken cancellationToken = null) { }

	[AsyncStateMachine(typeof(<RunOnThreadPool>d__103`1))]
	[NullableContext(2)]
	public static UniTask<T> RunOnThreadPool(Func<UniTask`1<T>> func, bool configureAwait = true, CancellationToken cancellationToken = null) { }

	public UniTask<Boolean> SuppressCancellationThrow() { }

	public static SwitchToMainThreadAwaitable SwitchToMainThread(CancellationToken cancellationToken = null) { }

	public static SwitchToThreadPoolAwaitable SwitchToThreadPool() { }

	[NullableContext(1)]
	public virtual string ToString() { }

	[NullableContext(1)]
	public static void Void(Func<UniTaskVoid> asyncAction) { }

	[NullableContext(1)]
	public static void Void(Func<CancellationToken, UniTaskVoid> asyncAction, CancellationToken cancellationToken) { }

	[NullableContext(1)]
	public static UniTask WaitForEndOfFrame(MonoBehaviour coroutineRunner, CancellationToken cancellationToken, bool cancelImmediately = false) { }

	public static UniTask WaitForFixedUpdate(CancellationToken cancellationToken, bool cancelImmediately = false) { }

	public static UniTask WaitForSeconds(float duration, bool ignoreTimeScale = false, PlayerLoopTiming delayTiming = 8, CancellationToken cancellationToken = null, bool cancelImmediately = false) { }

	public static UniTask WaitForSeconds(int duration, bool ignoreTimeScale = false, PlayerLoopTiming delayTiming = 8, CancellationToken cancellationToken = null, bool cancelImmediately = false) { }

	[NullableContext(1)]
	public static UniTask WaitUntil(Func<Boolean> predicate, PlayerLoopTiming timing = 8, CancellationToken cancellationToken = null, bool cancelImmediately = false) { }

	[NullableContext(1)]
	public static UniTask WaitWhile(Func<Boolean> predicate, PlayerLoopTiming timing = 8, CancellationToken cancellationToken = null, bool cancelImmediately = false) { }

	public static UniTask<ValueTuple`3<T1, T2, T3>> WhenAll(UniTask<T1> task1, UniTask<T2> task2, UniTask<T3> task3) { }

	[NullableContext(2)]
	public static UniTask<T[]> WhenAll(IEnumerable<UniTask`1<T>> tasks) { }

	[NullableContext(1)]
	public static UniTask WhenAll(IEnumerable<UniTask> tasks) { }

	public static UniTask<ValueTuple`3<Int32, T1, T2>> WhenAny(UniTask<T1> task1, UniTask<T2> task2) { }

	[NullableContext(2)]
	public static IUniTaskAsyncEnumerable<WhenEachResult`1<T>> WhenEach(IEnumerable<UniTask`1<T>> tasks) { }

	public static UniTask Yield(CancellationToken cancellationToken, bool cancelImmediately = false) { }

	public static YieldAwaitable Yield() { }

	public static YieldAwaitable Yield(PlayerLoopTiming timing) { }

	public static UniTask Yield(PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately = false) { }

}

