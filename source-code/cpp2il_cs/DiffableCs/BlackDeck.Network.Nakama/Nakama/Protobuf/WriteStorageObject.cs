namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class WriteStorageObject : IMessage<WriteStorageObject>, IMessage, IEquatable<WriteStorageObject>, IDeepCloneable<WriteStorageObject>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal WriteStorageObject <.cctor>b__54_0() { }

	}

	private static readonly MessageParser<WriteStorageObject> _parser; //Field offset: 0x0
	public const int CollectionFieldNumber = 1; //Field offset: 0x0
	public const int KeyFieldNumber = 2; //Field offset: 0x0
	public const int ValueFieldNumber = 3; //Field offset: 0x0
	public const int VersionFieldNumber = 4; //Field offset: 0x0
	public const int PermissionReadFieldNumber = 5; //Field offset: 0x0
	public const int PermissionWriteFieldNumber = 6; //Field offset: 0x0
	private static readonly FieldCodec<Nullable`1<Int32>> _single_permissionRead_codec; //Field offset: 0x8
	private static readonly FieldCodec<Nullable`1<Int32>> _single_permissionWrite_codec; //Field offset: 0x10
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string collection_; //Field offset: 0x18
	private string key_; //Field offset: 0x20
	private string value_; //Field offset: 0x28
	private string version_; //Field offset: 0x30
	private Nullable<Int32> permissionRead_; //Field offset: 0x38
	private Nullable<Int32> permissionWrite_; //Field offset: 0x40

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Collection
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
	public string Key
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<WriteStorageObject> Parser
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
	public Nullable<Int32> PermissionRead
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Nullable<Int32> PermissionWrite
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Value
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Version
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static WriteStorageObject() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WriteStorageObject() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public WriteStorageObject(WriteStorageObject other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override WriteStorageObject Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(WriteStorageObject other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public string get_Collection() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_Key() { }

	public static MessageParser<WriteStorageObject> get_Parser() { }

	public Nullable<Int32> get_PermissionRead() { }

	public Nullable<Int32> get_PermissionWrite() { }

	public string get_Value() { }

	public string get_Version() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(WriteStorageObject other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Collection(string value) { }

	public void set_Key(string value) { }

	public void set_PermissionRead(Nullable<Int32> value) { }

	public void set_PermissionWrite(Nullable<Int32> value) { }

	public void set_Value(string value) { }

	public void set_Version(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

