namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FileDescriptorProto : IMessage<FileDescriptorProto>, IMessage, IEquatable<FileDescriptorProto>, IDeepCloneable<FileDescriptorProto>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FileDescriptorProto <.cctor>b__109_0() { }

	}

	private static readonly MessageParser<FileDescriptorProto> _parser; //Field offset: 0x0
	private static readonly string NameDefaultValue; //Field offset: 0x8
	private static readonly string PackageDefaultValue; //Field offset: 0x10
	private static readonly FieldCodec<String> _repeated_dependency_codec; //Field offset: 0x18
	private static readonly FieldCodec<Int32> _repeated_publicDependency_codec; //Field offset: 0x20
	private static readonly FieldCodec<Int32> _repeated_weakDependency_codec; //Field offset: 0x28
	private static readonly FieldCodec<String> _repeated_optionDependency_codec; //Field offset: 0x30
	private static readonly FieldCodec<DescriptorProto> _repeated_messageType_codec; //Field offset: 0x38
	private static readonly FieldCodec<EnumDescriptorProto> _repeated_enumType_codec; //Field offset: 0x40
	private static readonly FieldCodec<ServiceDescriptorProto> _repeated_service_codec; //Field offset: 0x48
	private static readonly FieldCodec<FieldDescriptorProto> _repeated_extension_codec; //Field offset: 0x50
	private static readonly string SyntaxDefaultValue; //Field offset: 0x58
	private static readonly Edition EditionDefaultValue; //Field offset: 0x60
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int _hasBits0; //Field offset: 0x18
	private string name_; //Field offset: 0x20
	private string package_; //Field offset: 0x28
	private readonly RepeatedField<String> dependency_; //Field offset: 0x30
	private readonly RepeatedField<Int32> publicDependency_; //Field offset: 0x38
	private readonly RepeatedField<Int32> weakDependency_; //Field offset: 0x40
	private readonly RepeatedField<String> optionDependency_; //Field offset: 0x48
	private readonly RepeatedField<DescriptorProto> messageType_; //Field offset: 0x50
	private readonly RepeatedField<EnumDescriptorProto> enumType_; //Field offset: 0x58
	private readonly RepeatedField<ServiceDescriptorProto> service_; //Field offset: 0x60
	private readonly RepeatedField<FieldDescriptorProto> extension_; //Field offset: 0x68
	private FileOptions options_; //Field offset: 0x70
	private SourceCodeInfo sourceCodeInfo_; //Field offset: 0x78
	private string syntax_; //Field offset: 0x80
	private Edition edition_; //Field offset: 0x88

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<String> Dependency
	{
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
	public Edition Edition
	{
		 get { } //Length: 112
		 set { } //Length: 20
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EnumDescriptorProto> EnumType
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FieldDescriptorProto> Extension
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasEdition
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
	public bool HasPackage
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasSyntax
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DescriptorProto> MessageType
	{
		 get { } //Length: 8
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
	public RepeatedField<String> OptionDependency
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FileOptions Options
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Package
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FileDescriptorProto> Parser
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
	public RepeatedField<Int32> PublicDependency
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ServiceDescriptorProto> Service
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SourceCodeInfo SourceCodeInfo
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Syntax
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Int32> WeakDependency
	{
		 get { } //Length: 8
	}

	private static FileDescriptorProto() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FileDescriptorProto(FileDescriptorProto other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FileDescriptorProto() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearEdition() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearName() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPackage() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearSyntax() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override FileDescriptorProto Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(FileDescriptorProto other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public RepeatedField<String> get_Dependency() { }

	public static MessageDescriptor get_Descriptor() { }

	public Edition get_Edition() { }

	public RepeatedField<EnumDescriptorProto> get_EnumType() { }

	public RepeatedField<FieldDescriptorProto> get_Extension() { }

	public bool get_HasEdition() { }

	public bool get_HasName() { }

	public bool get_HasPackage() { }

	public bool get_HasSyntax() { }

	public RepeatedField<DescriptorProto> get_MessageType() { }

	public string get_Name() { }

	public RepeatedField<String> get_OptionDependency() { }

	public FileOptions get_Options() { }

	public string get_Package() { }

	public static MessageParser<FileDescriptorProto> get_Parser() { }

	public RepeatedField<Int32> get_PublicDependency() { }

	public RepeatedField<ServiceDescriptorProto> get_Service() { }

	public SourceCodeInfo get_SourceCodeInfo() { }

	public string get_Syntax() { }

	public RepeatedField<Int32> get_WeakDependency() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(FileDescriptorProto other) { }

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

	public void set_Edition(Edition value) { }

	public void set_Name(string value) { }

	public void set_Options(FileOptions value) { }

	public void set_Package(string value) { }

	public void set_SourceCodeInfo(SourceCodeInfo value) { }

	public void set_Syntax(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

