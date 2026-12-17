namespace System.Threading.Tasks;

[AsyncMethodBuilder(typeof(AsyncValueTaskMethodBuilder))]
[IsReadOnly]
internal struct ValueTask : IEquatable<ValueTask>
{
	private static readonly Task s_canceledTask; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly Task <CompletedTask>k__BackingField; //Field offset: 0x8
	internal readonly object _obj; //Field offset: 0x0
	internal readonly short _token; //Field offset: 0x8
	internal readonly bool _continueOnCapturedContext; //Field offset: 0xA

	internal static Task CompletedTask
	{
		[CompilerGenerated]
		internal get { } //Length: 88
	}

	public bool IsCompleted
	{
		 get { } //Length: 264
	}

	private static ValueTask() { }

	public ValueTask(Task task) { }

	private ValueTask(object obj, short token, bool continueOnCapturedContext) { }

	public ConfiguredValueTaskAwaitable ConfigureAwait(bool continueOnCapturedContext) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(ValueTask other) { }

	[CompilerGenerated]
	internal static Task get_CompletedTask() { }

	public bool get_IsCompleted() { }

	public ValueTaskAwaiter GetAwaiter() { }

	public virtual int GetHashCode() { }

	[StackTraceHidden]
	internal void ThrowIfCompletedUnsuccessfully() { }

}

