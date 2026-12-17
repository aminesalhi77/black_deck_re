namespace System.Runtime.CompilerServices;

[IsReadOnly]
internal struct ValueTaskAwaiter : ICriticalNotifyCompletion
{
	private readonly ValueTask<TResult> _value; //Field offset: 0x0

	public override void UnsafeOnCompleted(Action continuation) { }

}

