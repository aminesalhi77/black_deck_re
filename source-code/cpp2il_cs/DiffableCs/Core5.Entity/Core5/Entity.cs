namespace Core5;

[DebuggerDisplay("{ToString(),nq}")]
[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public sealed class Entity : IDictionary<String, Object>, ICollection<KeyValuePair`2<String, Object>>, IEnumerable<KeyValuePair`2<String, Object>>, IEnumerable, IReadOnlyDictionary<String, Object>, IReadOnlyCollection<KeyValuePair`2<String, Object>>, IMessage<Entity>, IMessage, IEquatable<Entity>, IDeepCloneable<Entity>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal Entity <.cctor>b__69_0() { }

	}

	[Nullable(0)]
	private static readonly MessageParser<Entity> _parser; //Field offset: 0x0
	public const int ItemsFieldNumber = 1; //Field offset: 0x0
	[Nullable(0)]
	private static readonly Codec<UInt32, Value> _map_items_codec; //Field offset: 0x8
	private int _hashCodeCache; //Field offset: 0x10
	[Nullable(0)]
	private UnknownFieldSet _unknownFields; //Field offset: 0x18
	[Nullable(0)]
	private readonly MapField<UInt32, Value> items_; //Field offset: 0x20

	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1})]
	public ICollection<KeyValuePair`2<UInt32, Value>> Collection
	{
		 get { } //Length: 8
	}

	public override int Count
	{
		 get { } //Length: 80
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Nullable(0)]
	public static MessageDescriptor Descriptor
	{
		[NullableContext(0)]
		 get { } //Length: 260
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 80
	}

	public override object Item
	{
		 get { } //Length: 152
		 set { } //Length: 200
	}

	public object Item
	{
		 get { } //Length: 96
		 set { } //Length: 148
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Nullable(0)]
	public MapField<UInt32, Value> Items
	{
		[NullableContext(0)]
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Nullable(0)]
	public static MessageParser<Entity> Parser
	{
		[NullableContext(0)]
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Nullable(0)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		[NullableContext(0)]
		private get { } //Length: 76
	}

	private override ICollection<String> System.Collections.Generic.IDictionary<System.String,System.Object>.Keys
	{
		private get { } //Length: 152
	}

	private override ICollection<Object> System.Collections.Generic.IDictionary<System.String,System.Object>.Values
	{
		private get { } //Length: 152
	}

	private override IEnumerable<String> System.Collections.Generic.IReadOnlyDictionary<System.String,System.Object>.Keys
	{
		private get { } //Length: 152
	}

	private override IEnumerable<Object> System.Collections.Generic.IReadOnlyDictionary<System.String,System.Object>.Values
	{
		private get { } //Length: 152
	}

	private static Entity() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[NullableContext(0)]
	public Entity(Entity other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Entity() { }

	public Entity(IDictionary<String, Value> dictionary) { }

	public override void Add(KeyValuePair<String, Object> item) { }

	public override void Add(string keyName, object obj) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	public override void Clear() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[NullableContext(0)]
	public override Entity Clone() { }

	public bool Contains(Entity entity) { }

	public override bool Contains(KeyValuePair<String, Object> item) { }

	public override bool ContainsKey(string keyName) { }

	public override void CopyTo(KeyValuePair<String, Object>[] array, int arrayIndex) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[NullableContext(0)]
	public override bool Equals(Entity other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[NullableContext(0)]
	public virtual bool Equals(object other) { }

	public static Entity FromJson(string json) { }

	public ICollection<KeyValuePair`2<UInt32, Value>> get_Collection() { }

	public override int get_Count() { }

	[NullableContext(0)]
	public static MessageDescriptor get_Descriptor() { }

	public override bool get_IsReadOnly() { }

	public object get_Item(uint key) { }

	public override object get_Item(string keyName) { }

	[NullableContext(0)]
	public MapField<UInt32, Value> get_Items() { }

	[NullableContext(0)]
	public static MessageParser<Entity> get_Parser() { }

	public override IEnumerator<KeyValuePair`2<String, Object>> GetEnumerator() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	public int GetHashCodeWithCache(bool recalculate = false) { }

	public bool HasField(string fieldName, object fieldValue) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[NullableContext(0)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[NullableContext(0)]
	public override void MergeFrom(Entity other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	[NullableContext(0)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public static Entity ReadFromStream(Stream stream) { }

	public override bool Remove(string keyName) { }

	public override bool Remove(KeyValuePair<String, Object> item) { }

	public override void set_Item(string keyName, object value) { }

	public void set_Item(uint key, object value) { }

	private override ICollection<String> System.Collections.Generic.IDictionary<System.String,System.Object>.get_Keys() { }

	private override ICollection<Object> System.Collections.Generic.IDictionary<System.String,System.Object>.get_Values() { }

	private override IEnumerable<String> System.Collections.Generic.IReadOnlyDictionary<System.String,System.Object>.get_Keys() { }

	private override IEnumerable<Object> System.Collections.Generic.IReadOnlyDictionary<System.String,System.Object>.get_Values() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public string ToJson(bool formated) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[NullableContext(0)]
	public virtual string ToString() { }

	public override bool TryGetValue(string keyName, out object obj) { }

	public bool TryGetValue(uint key, out object obj) { }

	public void UpdateFrom(Entity entity) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[NullableContext(0)]
	public override void WriteTo(CodedOutputStream output) { }

	public void WriteToStream(Stream stream) { }

}

