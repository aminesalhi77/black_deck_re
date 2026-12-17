namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class WriteStorageObjectsRequest : IMessage<WriteStorageObjectsRequest>, IMessage, IEquatable<WriteStorageObjectsRequest>, IDeepCloneable<WriteStorageObjectsRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal WriteStorageObjectsRequest <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<WriteStorageObjectsRequest> _parser; //Field offset: 0x0
	public const int ObjectsFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<WriteStorageObject> _repeated_objects_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<WriteStorageObject> objects_; //Field offset: 0x18

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<WriteStorageObject> Objects
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<WriteStorageObjectsRequest> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static WriteStorageObjectsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WriteStorageObjectsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WriteStorageObjectsRequest(WriteStorageObjectsRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override WriteStorageObjectsRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(WriteStorageObjectsRequest other) { }

	public static MessageDescriptor get_Descriptor() { }

	public RepeatedField<WriteStorageObject> get_Objects() { }

	public static MessageParser<WriteStorageObjectsRequest> get_Parser() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(WriteStorageObjectsRequest other) { }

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

