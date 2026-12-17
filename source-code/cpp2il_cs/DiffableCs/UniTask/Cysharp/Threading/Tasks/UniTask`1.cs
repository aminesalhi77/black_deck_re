namespace Cysharp.Threading.Tasks;

[AsyncMethodBuilder(typeof(AsyncUniTaskMethodBuilder`1))]
[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
public struct UniTask
{
	[IsReadOnly]
	[Nullable(0)]
	internal struct Awaiter : ICriticalNotifyCompletion
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private readonly UniTask<T> task; //Field offset: 0x0

		public bool IsCompleted
		{
			[DebuggerHidden]
			 get { } //Length: 220
		}

		[DebuggerHidden]
		public Awaiter(in UniTask<T>& task) { }

		[DebuggerHidden]
		public bool get_IsCompleted() { }

		[DebuggerHidden]
		public T GetResult() { }

		[DebuggerHidden]
		public void SourceOnCompleted(Action<Object> continuation, object state) { }

		[DebuggerHidden]
		public override void UnsafeOnCompleted(Action continuation) { }

	}

	private readonly IUniTaskSource<T> source; //Field offset: 0x0
	private readonly T result; //Field offset: 0x0
	private readonly short token; //Field offset: 0x0

	public UniTaskStatus Status
	{
		[DebuggerHidden]
		 get { } //Length: 184
	}

	[DebuggerHidden]
	public UniTask`1(T result) { }

	[DebuggerHidden]
	public UniTask`1(IUniTaskSource<T> source, short token) { }

	public UniTask AsUniTask() { }

	[DebuggerHidden]
	public UniTaskStatus get_Status() { }

	[DebuggerHidden]
	[NullableContext(0)]
	public Awaiter<T> GetAwaiter() { }

	public static UniTask op_Implicit(UniTask<T> self) { }

	public virtual string ToString() { }

}

