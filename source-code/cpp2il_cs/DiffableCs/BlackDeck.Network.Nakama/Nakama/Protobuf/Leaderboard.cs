namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Leaderboard : IMessage<Leaderboard>, IMessage, IEquatable<Leaderboard>, IDeepCloneable<Leaderboard>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Leaderboard <.cctor>b__62_0() { }

	}

	private static readonly MessageParser<Leaderboard> _parser; //Field offset: 0x0
	public const int CreateTimeFieldNumber = 7; //Field offset: 0x0
	public const int MetadataFieldNumber = 6; //Field offset: 0x0
	public const int NextResetFieldNumber = 5; //Field offset: 0x0
	public const int AuthoritativeFieldNumber = 8; //Field offset: 0x0
	public const int OperatorFieldNumber = 3; //Field offset: 0x0
	public const int PrevResetFieldNumber = 4; //Field offset: 0x0
	public const int SortOrderFieldNumber = 2; //Field offset: 0x0
	public const int IdFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string id_; //Field offset: 0x18
	private uint sortOrder_; //Field offset: 0x20
	private Operator operator_; //Field offset: 0x24
	private uint prevReset_; //Field offset: 0x28
	private uint nextReset_; //Field offset: 0x2C
	private string metadata_; //Field offset: 0x30
	private Timestamp createTime_; //Field offset: 0x38
	private bool authoritative_; //Field offset: 0x40

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Authoritative
	{
		 get { } //Length: 8
		 set { } //Length: 12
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
	public string Id
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Metadata
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NextReset
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Operator Operator
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Leaderboard> Parser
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
	public uint PrevReset
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint SortOrder
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static Leaderboard() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Leaderboard() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Leaderboard(Leaderboard other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override Leaderboard Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(Leaderboard other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public bool get_Authoritative() { }

	public Timestamp get_CreateTime() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_Id() { }

	public string get_Metadata() { }

	public uint get_NextReset() { }

	public Operator get_Operator() { }

	public static MessageParser<Leaderboard> get_Parser() { }

	public uint get_PrevReset() { }

	public uint get_SortOrder() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(Leaderboard other) { }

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

	public void set_Authoritative(bool value) { }

	public void set_CreateTime(Timestamp value) { }

	public void set_Id(string value) { }

	public void set_Metadata(string value) { }

	public void set_NextReset(uint value) { }

	public void set_Operator(Operator value) { }

	public void set_PrevReset(uint value) { }

	public void set_SortOrder(uint value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

