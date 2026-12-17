namespace Google.Protobuf.WellKnownTypes;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Field : IMessage<Field>, IMessage, IEquatable<Field>, IDeepCloneable<Field>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Field <.cctor>b__73_0() { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		internal enum Cardinality
		{
			Unknown = 0,
			Optional = 1,
			Required = 2,
			Repeated = 3,
		}

		internal enum Kind
		{
			TypeUnknown = 0,
			TypeDouble = 1,
			TypeFloat = 2,
			TypeInt64 = 3,
			TypeUint64 = 4,
			TypeInt32 = 5,
			TypeFixed64 = 6,
			TypeFixed32 = 7,
			TypeBool = 8,
			TypeString = 9,
			TypeGroup = 10,
			TypeMessage = 11,
			TypeBytes = 12,
			TypeUint32 = 13,
			TypeEnum = 14,
			TypeSfixed32 = 15,
			TypeSfixed64 = 16,
			TypeSint32 = 17,
			TypeSint64 = 18,
		}


	}

	private static readonly MessageParser<Field> _parser; //Field offset: 0x0
	private static readonly FieldCodec<Option> _repeated_options_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Kind kind_; //Field offset: 0x18
	private Cardinality cardinality_; //Field offset: 0x1C
	private int number_; //Field offset: 0x20
	private string name_; //Field offset: 0x28
	private string typeUrl_; //Field offset: 0x30
	private int oneofIndex_; //Field offset: 0x38
	private bool packed_; //Field offset: 0x3C
	private readonly RepeatedField<Option> options_; //Field offset: 0x40
	private string jsonName_; //Field offset: 0x48
	private string defaultValue_; //Field offset: 0x50

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Cardinality Cardinality
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DefaultValue
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string JsonName
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Kind Kind
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Number
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OneofIndex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Option> Options
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Packed
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Field> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TypeUrl
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static Field() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Field() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Field(Field other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override Field Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(Field other) { }

	public Cardinality get_Cardinality() { }

	public string get_DefaultValue() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_JsonName() { }

	public Kind get_Kind() { }

	public string get_Name() { }

	public int get_Number() { }

	public int get_OneofIndex() { }

	public RepeatedField<Option> get_Options() { }

	public bool get_Packed() { }

	public static MessageParser<Field> get_Parser() { }

	public string get_TypeUrl() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(Field other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Cardinality(Cardinality value) { }

	public void set_DefaultValue(string value) { }

	public void set_JsonName(string value) { }

	public void set_Kind(Kind value) { }

	public void set_Name(string value) { }

	public void set_Number(int value) { }

	public void set_OneofIndex(int value) { }

	public void set_Packed(bool value) { }

	public void set_TypeUrl(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

