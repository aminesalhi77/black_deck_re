namespace Cysharp.Threading.Tasks;

public abstract class MoveNextSource : IUniTaskSource<Boolean>, IUniTaskSource, IValueTaskSource, IValueTaskSource<Boolean>
{
	protected UniTaskCompletionSourceCore<Boolean> completionSource; //Field offset: 0x10

	protected MoveNextSource() { }

	private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

	public override bool GetResult(short token) { }

	public override UniTaskStatus GetStatus(short token) { }

	[NullableContext(1)]
	public override void OnCompleted(Action<Object> continuation, object state, short token) { }

	public override UniTaskStatus UnsafeGetStatus() { }

}

