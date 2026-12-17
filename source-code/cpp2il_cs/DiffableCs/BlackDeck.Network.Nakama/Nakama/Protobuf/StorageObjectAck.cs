namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class StorageObjectAck : IMessage<StorageObjectAck>, IMessage, IEquatable<StorageObjectAck>, IDeepCloneable<StorageObjectAck>, IBufferMessage, IApiStorageObjectAck
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal StorageObjectAck <.cctor>b__56_0() { }

	}

	private static readonly MessageParser<StorageObjectAck> _parser; //Field offset: 0x0
	public const int CollectionFieldNumber = 1; //Field offset: 0x0
	public const int KeyFieldNumber = 2; //Field offset: 0x0
	public const int VersionFieldNumber = 3; //Field offset: 0x0
	public const int UserIdFieldNumber = 4; //Field offset: 0x0
	public const int CreateTimeFieldNumber = 5; //Field offset: 0x0
	public const int UpdateTimeFieldNumber = 6; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string collection_; //Field offset: 0x18
	private string key_; //Field offset: 0x20
	private string version_; //Field offset: 0x28
	private string userId_; //Field offset: 0x30
	private Timestamp createTime_; //Field offset: 0x38
	private Timestamp updateTime_; //Field offset: 0x40

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string Collection
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp CreateTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string Key
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[Nullable(1)]
	private override string Nakama.IApiStorageObjectAck.CreateTime
	{
		[NullableContext(1)]
		private get { } //Length: 12
	}

	[Nullable(1)]
	private override string Nakama.IApiStorageObjectAck.UpdateTime
	{
		[NullableContext(1)]
		private get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<StorageObjectAck> Parser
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
	public Timestamp UpdateTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string UserId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string Version
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static StorageObjectAck() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StorageObjectAck() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StorageObjectAck(StorageObjectAck other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override StorageObjectAck Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(StorageObjectAck other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public override string get_Collection() { }

	public Timestamp get_CreateTime() { }

	public static MessageDescriptor get_Descriptor() { }

	public override string get_Key() { }

	public static MessageParser<StorageObjectAck> get_Parser() { }

	public Timestamp get_UpdateTime() { }

	public override string get_UserId() { }

	public override string get_Version() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(StorageObjectAck other) { }

	[NullableContext(1)]
	private override string Nakama.IApiStorageObjectAck.get_CreateTime() { }

	[NullableContext(1)]
	private override string Nakama.IApiStorageObjectAck.get_UpdateTime() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Collection(string value) { }

	public void set_CreateTime(Timestamp value) { }

	public void set_Key(string value) { }

	public void set_UpdateTime(Timestamp value) { }

	public void set_UserId(string value) { }

	public void set_Version(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

