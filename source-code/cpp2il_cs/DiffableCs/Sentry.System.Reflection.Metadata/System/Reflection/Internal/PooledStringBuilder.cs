namespace System.Reflection.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class PooledStringBuilder
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public ObjectPool<PooledStringBuilder> pool; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal PooledStringBuilder <CreatePool>b__0() { }

	}

	private static readonly ObjectPool<PooledStringBuilder> s_poolInstance; //Field offset: 0x0
	public readonly StringBuilder Builder; //Field offset: 0x10
	private readonly ObjectPool<PooledStringBuilder> _pool; //Field offset: 0x18

	private static PooledStringBuilder() { }

	private PooledStringBuilder(ObjectPool<PooledStringBuilder> pool) { }

	public static ObjectPool<PooledStringBuilder> CreatePool() { }

	public void Free() { }

	public static PooledStringBuilder GetInstance() { }

	public string ToStringAndFree() { }

}

