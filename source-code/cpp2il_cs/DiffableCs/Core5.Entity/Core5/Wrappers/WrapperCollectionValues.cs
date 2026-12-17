namespace Core5.Wrappers;

[Nullable(0)]
[NullableContext(1)]
public class WrapperCollectionValues : ICollection<Object>, IEnumerable<Object>, IEnumerable
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass6_0
	{
		[Nullable(0)]
		public Value casted; //Field offset: 0x10
		[Nullable(0)]
		public object item; //Field offset: 0x18

		public <>c__DisplayClass6_0() { }

		[NullableContext(0)]
		internal bool <Contains>b__0(Value value) { }

		[NullableContext(0)]
		internal bool <Contains>b__1(Value value) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		[Nullable(0)]
		public object item; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		[NullableContext(0)]
		internal bool <Remove>b__0(Value value) { }

	}

	private readonly ICollection<Value> _collection; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 160
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 164
	}

	public WrapperCollectionValues(ICollection<Value> collection) { }

	public override void Add(object item) { }

	public override void Clear() { }

	public override bool Contains(object item) { }

	public override void CopyTo(Object[] array, int arrayIndex) { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override IEnumerator<Object> GetEnumerator() { }

	public override bool Remove(object item) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

