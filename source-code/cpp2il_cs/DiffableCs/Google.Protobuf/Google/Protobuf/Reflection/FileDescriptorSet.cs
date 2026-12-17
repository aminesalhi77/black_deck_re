namespace Google.Protobuf.Reflection;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class FileDescriptorSet : IExtendableMessage<FileDescriptorSet>, IMessage<FileDescriptorSet>, IMessage, IEquatable<FileDescriptorSet>, IDeepCloneable<FileDescriptorSet>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal FileDescriptorSet <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<FileDescriptorSet> _parser; //Field offset: 0x0
	private static readonly FieldCodec<FileDescriptorProto> _repeated_file_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	internal ExtensionSet<FileDescriptorSet> _extensions; //Field offset: 0x18
	private readonly RepeatedField<FileDescriptorProto> file_; //Field offset: 0x20

	private ExtensionSet<FileDescriptorSet> _Extensions
	{
		private get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FileDescriptorProto> File
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FileDescriptorSet> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static FileDescriptorSet() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FileDescriptorSet() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FileDescriptorSet(FileDescriptorSet other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	public override void ClearExtension(Extension<FileDescriptorSet, TValue> extension) { }

	public override void ClearExtension(RepeatedExtension<FileDescriptorSet, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override FileDescriptorSet Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(FileDescriptorSet other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	private ExtensionSet<FileDescriptorSet> get__Extensions() { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<FileDescriptorProto> get_File() { }

	public static MessageParser<FileDescriptorSet> get_Parser() { }

	public override TValue GetExtension(Extension<FileDescriptorSet, TValue> extension) { }

	public override RepeatedField<TValue> GetExtension(RepeatedExtension<FileDescriptorSet, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	public override RepeatedField<TValue> GetOrInitializeExtension(RepeatedExtension<FileDescriptorSet, TValue> extension) { }

	public override bool HasExtension(Extension<FileDescriptorSet, TValue> extension) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(FileDescriptorSet other) { }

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

	public override void SetExtension(Extension<FileDescriptorSet, TValue> extension, TValue value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

