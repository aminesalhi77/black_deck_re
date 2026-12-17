namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class StorageObject : IMessage<StorageObject>, IMessage, IEquatable<StorageObject>, IDeepCloneable<StorageObject>, IBufferMessage, IApiStorageObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal StorageObject <.cctor>b__71_0() { }

	}

	private static readonly MessageParser<StorageObject> _parser; //Field offset: 0x0
	public const int CollectionFieldNumber = 1; //Field offset: 0x0
	public const int KeyFieldNumber = 2; //Field offset: 0x0
	public const int UserIdFieldNumber = 3; //Field offset: 0x0
	public const int ValueFieldNumber = 4; //Field offset: 0x0
	public const int UpdateTimeFieldNumber = 9; //Field offset: 0x0
	public const int VersionFieldNumber = 5; //Field offset: 0x0
	public const int CreateTimeFieldNumber = 8; //Field offset: 0x0
	public const int PermissionReadFieldNumber = 6; //Field offset: 0x0
	public const int PermissionWriteFieldNumber = 7; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string collection_; //Field offset: 0x18
	private string key_; //Field offset: 0x20
	private string userId_; //Field offset: 0x28
	private string value_; //Field offset: 0x30
	private string version_; //Field offset: 0x38
	private int permissionRead_; //Field offset: 0x40
	private int permissionWrite_; //Field offset: 0x44
	private Timestamp createTime_; //Field offset: 0x48
	private Timestamp updateTime_; //Field offset: 0x50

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
	private override string Nakama.IApiStorageObject.CreateTime
	{
		[NullableContext(1)]
		private get { } //Length: 12
	}

	[Nullable(1)]
	private override string Nakama.IApiStorageObject.UpdateTime
	{
		[NullableContext(1)]
		private get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<StorageObject> Parser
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
	public override int PermissionRead
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int PermissionWrite
	{
		 get { } //Length: 8
		 set { } //Length: 8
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
	public override string Value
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

	private static StorageObject() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StorageObject() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StorageObject(StorageObject other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override StorageObject Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(StorageObject other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public override string get_Collection() { }

	public Timestamp get_CreateTime() { }

	public static MessageDescriptor get_Descriptor() { }

	public override string get_Key() { }

	public static MessageParser<StorageObject> get_Parser() { }

	public override int get_PermissionRead() { }

	public override int get_PermissionWrite() { }

	public Timestamp get_UpdateTime() { }

	public override string get_UserId() { }

	public override string get_Value() { }

	public override string get_Version() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(StorageObject other) { }

	[NullableContext(1)]
	private override string Nakama.IApiStorageObject.get_CreateTime() { }

	[NullableContext(1)]
	private override string Nakama.IApiStorageObject.get_UpdateTime() { }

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

	public void set_PermissionRead(int value) { }

	public void set_PermissionWrite(int value) { }

	public void set_UpdateTime(Timestamp value) { }

	public void set_UserId(string value) { }

	public void set_Value(string value) { }

	public void set_Version(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

