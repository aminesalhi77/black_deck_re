namespace Core5;

[DebuggerDisplay("{ToString(),nq}")]
[DefaultMember("Item")]
public sealed class List : IMessage<List>, IMessage, IEquatable<List>, IDeepCloneable<List>, IBufferMessage, IList<Object>, ICollection<Object>, IEnumerable<Object>, IEnumerable, IReadOnlyList<Object>, IReadOnlyCollection<Object>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal List <.cctor>b__51_0() { }

	}

	private static readonly MessageParser<List> _parser; //Field offset: 0x0
	public const int ItemsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<Value> _repeated_items_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<Value> items_; //Field offset: 0x18
	private int _hashCodeCache; //Field offset: 0x20

	public override int Count
	{
		 get { } //Length: 72
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 80
	}

	[Nullable(1)]
	public override object Item
	{
		[NullableContext(1)]
		 get { } //Length: 96
		[NullableContext(1)]
		 set { } //Length: 148
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Value> Items
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<List> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static List() { }

	[NullableContext(1)]
	public List(Array array) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public List(List other) { }

	[NullableContext(1)]
	public List(ICollection<Value> collection) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public List() { }

	[NullableContext(1)]
	public override void Add(object item) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	public override void Clear() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override List Clone() { }

	[NullableContext(1)]
	public override bool Contains(object item) { }

	[NullableContext(1)]
	public override void CopyTo(Object[] array, int arrayIndex) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(List other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[NullableContext(1)]
	public static List FromJson(string json) { }

	public override int get_Count() { }

	public static MessageDescriptor get_Descriptor() { }

	public override bool get_IsReadOnly() { }

	[NullableContext(1)]
	public override object get_Item(int index) { }

	public RepeatedField<Value> get_Items() { }

	public static MessageParser<List> get_Parser() { }

	[NullableContext(1)]
	public override IEnumerator<Object> GetEnumerator() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	public int GetHashCodeWithCache(bool recalculate = false) { }

	[NullableContext(1)]
	public override int IndexOf(object item) { }

	[NullableContext(1)]
	public override void Insert(int index, object item) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(List other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[NullableContext(1)]
	public override bool Remove(object item) { }

	public override void RemoveAt(int index) { }

	[NullableContext(1)]
	public IEnumerable<T> SelectValue(Func<Object, T> selector) { }

	[NullableContext(1)]
	public override void set_Item(int index, object value) { }

	[NullableContext(1)]
	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	[NullableContext(1)]
	public string ToJson(bool formated) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

