namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class MethodDescriptorProto : IMessage<MethodDescriptorProto>, IMessage, IEquatable<MethodDescriptorProto>, IDeepCloneable<MethodDescriptorProto>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal MethodDescriptorProto <.cctor>b__73_0() { }

	}

	private static readonly MessageParser<MethodDescriptorProto> _parser; //Field offset: 0x0
	private static readonly string NameDefaultValue; //Field offset: 0x8
	private static readonly string InputTypeDefaultValue; //Field offset: 0x10
	private static readonly string OutputTypeDefaultValue; //Field offset: 0x18
	private static readonly bool ClientStreamingDefaultValue; //Field offset: 0x20
	private static readonly bool ServerStreamingDefaultValue; //Field offset: 0x21
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private int _hasBits0; //Field offset: 0x18
	private string name_; //Field offset: 0x20
	private string inputType_; //Field offset: 0x28
	private string outputType_; //Field offset: 0x30
	private MethodOptions options_; //Field offset: 0x38
	private bool clientStreaming_; //Field offset: 0x40
	private bool serverStreaming_; //Field offset: 0x41

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ClientStreaming
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasClientStreaming
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasInputType
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasName
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasOutputType
	{
		 get { } //Length: 16
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasServerStreaming
	{
		 get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string InputType
	{
		 get { } //Length: 100
		 set { } //Length: 124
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
	public MethodOptions Options
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OutputType
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MethodDescriptorProto> Parser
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
	public bool ServerStreaming
	{
		 get { } //Length: 112
		 set { } //Length: 24
	}

	private static MethodDescriptorProto() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MethodDescriptorProto() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MethodDescriptorProto(MethodDescriptorProto other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearClientStreaming() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearInputType() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearName() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearOutputType() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearServerStreaming() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override MethodDescriptorProto Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(MethodDescriptorProto other) { }

	public bool get_ClientStreaming() { }

	public static MessageDescriptor get_Descriptor() { }

	public bool get_HasClientStreaming() { }

	public bool get_HasInputType() { }

	public bool get_HasName() { }

	public bool get_HasOutputType() { }

	public bool get_HasServerStreaming() { }

	public string get_InputType() { }

	public string get_Name() { }

	public MethodOptions get_Options() { }

	public string get_OutputType() { }

	public static MessageParser<MethodDescriptorProto> get_Parser() { }

	public bool get_ServerStreaming() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(MethodDescriptorProto other) { }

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

	public void set_ClientStreaming(bool value) { }

	public void set_InputType(string value) { }

	public void set_Name(string value) { }

	public void set_Options(MethodOptions value) { }

	public void set_OutputType(string value) { }

	public void set_ServerStreaming(bool value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

