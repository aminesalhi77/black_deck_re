namespace Cysharp.Threading.Tasks.CompilerServices;

[Nullable(0)]
[NullableContext(1)]
internal sealed class AsyncUniTask : IStateMachineRunnerPromise<T>, IUniTaskSource<T>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T>, ITaskPoolNode<AsyncUniTask`2<TStateMachine, T>>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<TStateMachine, T> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.cctor>b__12_0() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
	private static TaskPool<AsyncUniTask`2<TStateMachine, T>> pool; //Field offset: 0x0
	private readonly Action returnDelegate; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Action <MoveNext>k__BackingField; //Field offset: 0x0
	private TStateMachine stateMachine; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private UniTaskCompletionSourceCore<T> core; //Field offset: 0x0
	private AsyncUniTask<TStateMachine, T> nextNode; //Field offset: 0x0

	public override Action MoveNext
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override AsyncUniTask<TStateMachine, T>& NextNode
	{
		 get { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public override UniTask<T> Task
	{
		[DebuggerHidden]
		 get { } //Length: 52
	}

	private static AsyncUniTask`2() { }

	private AsyncUniTask`2() { }

	[DebuggerHidden]
	private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

	[CompilerGenerated]
	public override Action get_MoveNext() { }

	public override AsyncUniTask<TStateMachine, T>& get_NextNode() { }

	[DebuggerHidden]
	public override UniTask<T> get_Task() { }

	[DebuggerHidden]
	public override T GetResult(short token) { }

	[DebuggerHidden]
	public override UniTaskStatus GetStatus(short token) { }

	[DebuggerHidden]
	public override void OnCompleted(Action<Object> continuation, object state, short token) { }

	private void Return() { }

	[DebuggerHidden]
	private void Run() { }

	[DebuggerHidden]
	public override void SetException(Exception exception) { }

	[DebuggerHidden]
	public override void SetResult(T result) { }

	public static void SetStateMachine(ref TStateMachine stateMachine, ref IStateMachineRunnerPromise<T>& runnerPromiseFieldRef) { }

	[DebuggerHidden]
	public override UniTaskStatus UnsafeGetStatus() { }

}

