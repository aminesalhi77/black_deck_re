namespace Sentry.Internal;

[IsReadOnly]
[Nullable(0)]
[NullableContext(1)]
internal struct PooledBuffer : IDisposable
{
	[CompilerGenerated]
	private readonly T[] <Array>k__BackingField; //Field offset: 0x0

	public T[] Array
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PooledBuffer`1(int minimumLength) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public T[] get_Array() { }

}

