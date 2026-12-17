namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FieldDescriptorProto : IMessage<FieldDescriptorProto>, IMessage, IEquatable<FieldDescriptorProto>, IDeepCloneable<FieldDescriptorProto>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FieldDescriptorProto <.cctor>b__119_0() { }

	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	internal static class Types
	{
		internal enum Label
		{
			Optional = 1,
			Repeated = 3,
			Required = 2,
		}

		internal enum Type
		{
			Double = 1,
			Float = 2,
			Int64 = 3,
			Uint64 = 4,
			Int32 = 5,
			Fixed64 = 6,
			Fixed32 = 7,
			Bool = 8,
			String = 9,
			Group = 10,
			Message = 11,
			Bytes = 12,
			Uint32 = 13,
			Enum = 14,
			Sfixed32 = 15,
			Sfixed64 = 16,
			Sint32 = 17,
			Sint64 = 18,
		}


	}

	private static readonly MessageParser<FieldDescriptorProto> _parser; //Field offset: 0x0
	private static readonly string NameDefaultValue; //Field offset: 0x8
	private static readonly int NumberDefaultValue; //Field offset: 0x10
	private static readonly Label LabelDefaultValue; //Field offset: 0x14
	private static readonly Type TypeDefaultValue; //Field offset: 0x18
	private static readonly string TypeNameDefaultValue; //Field offset: 0x20
	private static readonly string ExtendeeDefaultValue; //Field offset: 0x28
	private static readonly string DefaultValueDefaultValue; //Field offset: 0x30
	private static readonly int OneofIndexDefaultValue; //Field offset: 0x38
	private static readonly string JsonNameDefaultValue; //Field offset: 0x40
	private static readonly bool Proto3OptionalDefaultValue; //Field offset: 0x48
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int _hasBits0; //Field offset: 0x18
	private string name_; //Field offset: 0x20
	private int number_; //Field offset: 0x28
	private Label label_; //Field offset: 0x2C
	private Type type_; //Field offset: 0x30
	private string typeName_; //Field offset: 0x38
	private string extendee_; //Field offset: 0x40
	private string defaultValue_; //Field offset: 0x48
	private int oneofIndex_; //Field offset: 0x50
	private string jsonName_; //Field offset: 0x58
	private FieldOptions options_; //Field offset: 0x60
	private bool proto3Optional_; //Field offset: 0x68

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DefaultValue
	{
		 get { } //Length: 100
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
	public string Extendee
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasDefaultValue
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasExtendee
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasJsonName
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasLabel
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasName
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasNumber
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOneofIndex
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasProto3Optional
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasType
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasTypeName
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string JsonName
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Label Label
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Name
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Number
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OneofIndex
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldOptions Options
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FieldDescriptorProto> Parser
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
	public bool Proto3Optional
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Type Type
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TypeName
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	private static FieldDescriptorProto() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldDescriptorProto() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldDescriptorProto(FieldDescriptorProto other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearDefaultValue() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearExtendee() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearJsonName() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearLabel() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearName() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearNumber() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOneofIndex() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearProto3Optional() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearType() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearTypeName() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override FieldDescriptorProto Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(FieldDescriptorProto other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public string get_DefaultValue() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_Extendee() { }

	public bool get_HasDefaultValue() { }

	public bool get_HasExtendee() { }

	public bool get_HasJsonName() { }

	public bool get_HasLabel() { }

	public bool get_HasName() { }

	public bool get_HasNumber() { }

	public bool get_HasOneofIndex() { }

	public bool get_HasProto3Optional() { }

	public bool get_HasType() { }

	public bool get_HasTypeName() { }

	public string get_JsonName() { }

	public Label get_Label() { }

	public string get_Name() { }

	public int get_Number() { }

	public int get_OneofIndex() { }

	public FieldOptions get_Options() { }

	public static MessageParser<FieldDescriptorProto> get_Parser() { }

	public bool get_Proto3Optional() { }

	public Type get_Type() { }

	public string get_TypeName() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(FieldDescriptorProto other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_DefaultValue(string value) { }

	public void set_Extendee(string value) { }

	public void set_JsonName(string value) { }

	public void set_Label(Label value) { }

	public void set_Name(string value) { }

	public void set_Number(int value) { }

	public void set_OneofIndex(int value) { }

	public void set_Options(FieldOptions value) { }

	public void set_Proto3Optional(bool value) { }

	public void set_Type(Type value) { }

	public void set_TypeName(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

