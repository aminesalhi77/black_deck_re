namespace Cysharp.Threading.Tasks;

public class UniTaskCompletionSource : IUniTaskSource, IValueTaskSource
{
	private CancellationToken cancellationToken; //Field offset: 0x10
	[Nullable(1)]
	private ExceptionHolder exception; //Field offset: 0x18
	[Nullable(1)]
	private object gate; //Field offset: 0x20
	[Nullable(1)]
	private Action<Object> singleContinuation; //Field offset: 0x28
	[Nullable(1)]
	private object singleState; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1})]
	private List<ValueTuple`2<Action`1<Object>, Object>> secondaryContinuationList; //Field offset: 0x38
	private int intStatus; //Field offset: 0x40
	private bool handled; //Field offset: 0x44

	public UniTask Task
	{
		[DebuggerHidden]
		 get { } //Length: 44
	}

	public UniTaskCompletionSource() { }

	[DebuggerHidden]
	public UniTask get_Task() { }

	[DebuggerHidden]
	public override void GetResult(short token) { }

	[DebuggerHidden]
	public override UniTaskStatus GetStatus(short token) { }

	[DebuggerHidden]
	internal void MarkHandled() { }

	[DebuggerHidden]
	[NullableContext(1)]
	public override void OnCompleted(Action<Object> continuation, object state, short token) { }

	[DebuggerHidden]
	public override bool TrySetCanceled(CancellationToken cancellationToken = null) { }

	[DebuggerHidden]
	[NullableContext(1)]
	public override bool TrySetException(Exception exception) { }

	[DebuggerHidden]
	public override bool TrySetResult() { }

	[DebuggerHidden]
	private bool TrySignalCompletion(UniTaskStatus status) { }

	[DebuggerHidden]
	public override UniTaskStatus UnsafeGetStatus() { }

}

