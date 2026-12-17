namespace System.Runtime.CompilerServices;

[IsReadOnly]
internal struct ConfiguredValueTaskAwaitable
{
	[IsReadOnly]
	internal struct ConfiguredValueTaskAwaiter : ICriticalNotifyCompletion
	{
		private readonly ValueTask<TResult> _value; //Field offset: 0x0

		public override void UnsafeOnCompleted(Action continuation) { }

	}

	private readonly ValueTask<TResult> _value; //Field offset: 0x0

}

