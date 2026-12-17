namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class StorageObjectAcks : IMessage<StorageObjectAcks>, IMessage, IEquatable<StorageObjectAcks>, IDeepCloneable<StorageObjectAcks>, IBufferMessage, IApiStorageObjectAcks
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal StorageObjectAcks <.cctor>b__29_0() { }

	}

	private static readonly MessageParser<StorageObjectAcks> _parser; //Field offset: 0x0
	public const int AcksFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<StorageObjectAck> _repeated_acks_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<StorageObjectAck> acks_; //Field offset: 0x18

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<StorageObjectAck> Acks
	{
		 get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[Nullable(1)]
	private override IEnumerable<IApiStorageObjectAck> Nakama.IApiStorageObjectAcks.Acks
	{
		[NullableContext(1)]
		private get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<StorageObjectAcks> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static StorageObjectAcks() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StorageObjectAcks() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StorageObjectAcks(StorageObjectAcks other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override StorageObjectAcks Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(StorageObjectAcks other) { }

	public RepeatedField<StorageObjectAck> get_Acks() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<StorageObjectAcks> get_Parser() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(StorageObjectAcks other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[NullableContext(1)]
	private override IEnumerable<IApiStorageObjectAck> Nakama.IApiStorageObjectAcks.get_Acks() { }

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

