namespace Cysharp.Threading.Tasks;

[Nullable(0)]
[NullableContext(1)]
public class AutoResetUniTaskCompletionSource : IUniTaskSource<T>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T>, ITaskPoolNode<AutoResetUniTaskCompletionSource`1<T>>, IResolvePromise<T>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c<T> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.cctor>b__4_0() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
	private static TaskPool<AutoResetUniTaskCompletionSource`1<T>> pool; //Field offset: 0x0
	private AutoResetUniTaskCompletionSource<T> nextNode; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private UniTaskCompletionSourceCore<T> core; //Field offset: 0x0
	private short version; //Field offset: 0x0

	public override AutoResetUniTaskCompletionSource<T>& NextNode
	{
		 get { } //Length: 8
	}

	private static AutoResetUniTaskCompletionSource`1() { }

	private AutoResetUniTaskCompletionSource`1() { }

	[DebuggerHidden]
	public static AutoResetUniTaskCompletionSource<T> Create() { }

	[DebuggerHidden]
	public static AutoResetUniTaskCompletionSource<T> CreateFromCanceled(CancellationToken cancellationToken, out short token) { }

	[DebuggerHidden]
	private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

	public override AutoResetUniTaskCompletionSource<T>& get_NextNode() { }

	[DebuggerHidden]
	public override T GetResult(short token) { }

	[DebuggerHidden]
	public override UniTaskStatus GetStatus(short token) { }

	[DebuggerHidden]
	public override void OnCompleted(Action<Object> continuation, object state, short token) { }

	[DebuggerHidden]
	private bool TryReturn() { }

	[DebuggerHidden]
	public override bool TrySetCanceled(CancellationToken cancellationToken = null) { }

	[DebuggerHidden]
	public override bool TrySetResult(T result) { }

	[DebuggerHidden]
	public override UniTaskStatus UnsafeGetStatus() { }

}

