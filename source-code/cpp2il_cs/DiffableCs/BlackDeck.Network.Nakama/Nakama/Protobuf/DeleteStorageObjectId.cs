namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class DeleteStorageObjectId : IMessage<DeleteStorageObjectId>, IMessage, IEquatable<DeleteStorageObjectId>, IDeepCloneable<DeleteStorageObjectId>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal DeleteStorageObjectId <.cctor>b__37_0() { }

	}

	private static readonly MessageParser<DeleteStorageObjectId> _parser; //Field offset: 0x0
	public const int CollectionFieldNumber = 1; //Field offset: 0x0
	public const int KeyFieldNumber = 2; //Field offset: 0x0
	public const int VersionFieldNumber = 3; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string collection_; //Field offset: 0x18
	private string key_; //Field offset: 0x20
	private string version_; //Field offset: 0x28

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
	public static MessageParser<DeleteStorageObjectId> Parser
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
	public string Version
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static DeleteStorageObjectId() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeleteStorageObjectId() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DeleteStorageObjectId(DeleteStorageObjectId other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override DeleteStorageObjectId Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(DeleteStorageObjectId other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public string get_Collection() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_Key() { }

	public static MessageParser<DeleteStorageObjectId> get_Parser() { }

	public string get_Version() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(DeleteStorageObjectId other) { }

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

	public void set_Collection(string value) { }

	public void set_Key(string value) { }

	public void set_Version(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

