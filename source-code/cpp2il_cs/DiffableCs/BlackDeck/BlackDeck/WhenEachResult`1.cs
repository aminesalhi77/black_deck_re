namespace BlackDeck;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
public struct WhenEachResult
{
	[CompilerGenerated]
	private readonly T <Result>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private readonly Exception <Exception>k__BackingField; //Field offset: 0x0

	[Nullable(2)]
	public Exception Exception
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public bool IsCompletedSuccessfully
	{
		 get { } //Length: 48
	}

	public bool IsFaulted
	{
		 get { } //Length: 48
	}

	public T Result
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WhenEachResult`1(T result) { }

	public WhenEachResult`1(Exception exception) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public Exception get_Exception() { }

	public bool get_IsCompletedSuccessfully() { }

	public bool get_IsFaulted() { }

	[CompilerGenerated]
	public T get_Result() { }

	public T GetResult() { }

	public virtual string ToString() { }

	public void TryThrow() { }

}

