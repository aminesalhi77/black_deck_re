namespace System.Threading;

public readonly struct AsyncLocalValueChangedArgs<T>
{
	private readonly T PreviousValue;

	private readonly T CurrentValue;

	private readonly bool ThreadContextChanged;

	internal AsyncLocalValueChangedArgs(T previousValue, T currentValue, bool contextChanged)
	{
		this.PreviousValue__BackingField = default;
		this.CurrentValue__BackingField = default;
		this.ThreadContextChanged__BackingField = false;
	}
}
