namespace Cysharp.Threading.Tasks;

[Nullable(0)]
[NullableContext(1)]
public class UniTaskCompletionSource : IUniTaskSource<T>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T>, IResolvePromise<T>
{
	private CancellationToken cancellationToken; //Field offset: 0x0
	private T result; //Field offset: 0x0
	private ExceptionHolder exception; //Field offset: 0x0
	private object gate; //Field offset: 0x0
	private Action<Object> singleContinuation; //Field offset: 0x0
	private object singleState; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
	private List<ValueTuple`2<Action`1<Object>, Object>> secondaryContinuationList; //Field offset: 0x0
	private int intStatus; //Field offset: 0x0
	private bool handled; //Field offset: 0x0

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public UniTask<T> Task
	{
		[DebuggerHidden]
		 get { } //Length: 48
	}

	public UniTaskCompletionSource`1() { }

	[DebuggerHidden]
	private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

	[DebuggerHidden]
	public UniTask<T> get_Task() { }

	[DebuggerHidden]
	public override T GetResult(short token) { }

	[DebuggerHidden]
	public override UniTaskStatus GetStatus(short token) { }

	[DebuggerHidden]
	internal void MarkHandled() { }

	[DebuggerHidden]
	public override void OnCompleted(Action<Object> continuation, object state, short token) { }

	[DebuggerHidden]
	public override bool TrySetCanceled(CancellationToken cancellationToken = null) { }

	[DebuggerHidden]
	public override bool TrySetException(Exception exception) { }

	[DebuggerHidden]
	public override bool TrySetResult(T result) { }

	[DebuggerHidden]
	private bool TrySignalCompletion(UniTaskStatus status) { }

	[DebuggerHidden]
	public override UniTaskStatus UnsafeGetStatus() { }

}

