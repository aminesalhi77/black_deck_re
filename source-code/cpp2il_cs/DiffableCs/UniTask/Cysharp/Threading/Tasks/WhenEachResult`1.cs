namespace Cysharp.Threading.Tasks;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
public struct WhenEachResult
{
	[CompilerGenerated]
	private readonly T <Result>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Exception <Exception>k__BackingField; //Field offset: 0x0

	public Exception Exception
	{
		[CompilerGenerated]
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
	public Exception get_Exception() { }

	public bool get_IsCompletedSuccessfully() { }

	public bool get_IsFaulted() { }

	[CompilerGenerated]
	public T get_Result() { }

	public T GetResult() { }

	public virtual string ToString() { }

}

