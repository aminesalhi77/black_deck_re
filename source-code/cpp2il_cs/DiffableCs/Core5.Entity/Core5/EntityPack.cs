namespace Core5;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class EntityPack : IMessage<EntityPack>, IMessage, IEquatable<EntityPack>, IDeepCloneable<EntityPack>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal EntityPack <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<EntityPack> _parser; //Field offset: 0x0
	public const int MapFieldNumber = 1; //Field offset: 0x0
	private static readonly Codec<String, Entity> _map_map_codec; //Field offset: 0x8
	[CompilerGenerated]
	[Nullable(1)]
	private string <Name>k__BackingField; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x18
	private readonly MapField<String, Entity> map_; //Field offset: 0x20

	[Nullable(1)]
	public IDictionary<String, Entity> Content
	{
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<String, Entity> Map
	{
		 get { } //Length: 8
	}

	[Nullable(1)]
	public string Name
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EntityPack> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static EntityPack() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityPack(EntityPack other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityPack() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override EntityPack Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(EntityPack other) { }

	[NullableContext(1)]
	public IDictionary<String, Entity> get_Content() { }

	public static MessageDescriptor get_Descriptor() { }

	public MapField<String, Entity> get_Map() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_Name() { }

	public static MessageParser<EntityPack> get_Parser() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(EntityPack other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[NullableContext(1)]
	public void MergePacks(EntityPack entityPack) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	[NullableContext(1)]
	public static EntityPack ReadFromByteArray(Byte[] data) { }

	[NullableContext(1)]
	public static EntityPack ReadFromStream(Stream stream) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_Name(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

	[NullableContext(1)]
	public void WriteToStream(Stream stream) { }

}

