namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Tournament : IMessage<Tournament>, IMessage, IEquatable<Tournament>, IDeepCloneable<Tournament>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Tournament <.cctor>b__122_0() { }

	}

	private static readonly MessageParser<Tournament> _parser; //Field offset: 0x0
	public const int OperatorFieldNumber = 19; //Field offset: 0x0
	public const int PrevResetFieldNumber = 18; //Field offset: 0x0
	public const int StartActiveFieldNumber = 17; //Field offset: 0x0
	public const int DurationFieldNumber = 16; //Field offset: 0x0
	public const int EndTimeFieldNumber = 15; //Field offset: 0x0
	public const int StartTimeFieldNumber = 14; //Field offset: 0x0
	public const int CreateTimeFieldNumber = 13; //Field offset: 0x0
	public const int MetadataFieldNumber = 12; //Field offset: 0x0
	public const int NextResetFieldNumber = 11; //Field offset: 0x0
	public const int AuthoritativeFieldNumber = 20; //Field offset: 0x0
	public const int CanEnterFieldNumber = 9; //Field offset: 0x0
	public const int MaxNumScoreFieldNumber = 8; //Field offset: 0x0
	public const int MaxSizeFieldNumber = 7; //Field offset: 0x0
	public const int EndActiveFieldNumber = 10; //Field offset: 0x0
	public const int DescriptionFieldNumber = 3; //Field offset: 0x0
	public const int SizeFieldNumber = 6; //Field offset: 0x0
	public const int IdFieldNumber = 1; //Field offset: 0x0
	public const int SortOrderFieldNumber = 5; //Field offset: 0x0
	public const int TitleFieldNumber = 2; //Field offset: 0x0
	public const int CategoryFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string id_; //Field offset: 0x18
	private string title_; //Field offset: 0x20
	private string description_; //Field offset: 0x28
	private uint category_; //Field offset: 0x30
	private uint sortOrder_; //Field offset: 0x34
	private uint size_; //Field offset: 0x38
	private uint maxSize_; //Field offset: 0x3C
	private uint maxNumScore_; //Field offset: 0x40
	private bool canEnter_; //Field offset: 0x44
	private uint endActive_; //Field offset: 0x48
	private uint nextReset_; //Field offset: 0x4C
	private string metadata_; //Field offset: 0x50
	private Timestamp createTime_; //Field offset: 0x58
	private Timestamp startTime_; //Field offset: 0x60
	private Timestamp endTime_; //Field offset: 0x68
	private uint duration_; //Field offset: 0x70
	private uint startActive_; //Field offset: 0x74
	private uint prevReset_; //Field offset: 0x78
	private Operator operator_; //Field offset: 0x7C
	private bool authoritative_; //Field offset: 0x80

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Authoritative
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanEnter
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Category
	{
		 get { } //Length: 8
		 set { } //Length: 8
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
	public string Description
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
	public uint Duration
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EndActive
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp EndTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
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
	public uint MaxNumScore
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MaxSize
	{
		 get { } //Length: 8
		 set { } //Length: 8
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
	public static MessageParser<Tournament> Parser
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
	public uint Size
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint StartActive
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp StartTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Title
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static Tournament() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Tournament() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Tournament(Tournament other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override Tournament Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(Tournament other) { }

	public bool get_Authoritative() { }

	public bool get_CanEnter() { }

	public uint get_Category() { }

	public Timestamp get_CreateTime() { }

	public string get_Description() { }

	public static MessageDescriptor get_Descriptor() { }

	public uint get_Duration() { }

	public uint get_EndActive() { }

	public Timestamp get_EndTime() { }

	public string get_Id() { }

	public uint get_MaxNumScore() { }

	public uint get_MaxSize() { }

	public string get_Metadata() { }

	public uint get_NextReset() { }

	public Operator get_Operator() { }

	public static MessageParser<Tournament> get_Parser() { }

	public uint get_PrevReset() { }

	public uint get_Size() { }

	public uint get_SortOrder() { }

	public uint get_StartActive() { }

	public Timestamp get_StartTime() { }

	public string get_Title() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(Tournament other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Authoritative(bool value) { }

	public void set_CanEnter(bool value) { }

	public void set_Category(uint value) { }

	public void set_CreateTime(Timestamp value) { }

	public void set_Description(string value) { }

	public void set_Duration(uint value) { }

	public void set_EndActive(uint value) { }

	public void set_EndTime(Timestamp value) { }

	public void set_Id(string value) { }

	public void set_MaxNumScore(uint value) { }

	public void set_MaxSize(uint value) { }

	public void set_Metadata(string value) { }

	public void set_NextReset(uint value) { }

	public void set_Operator(Operator value) { }

	public void set_PrevReset(uint value) { }

	public void set_Size(uint value) { }

	public void set_SortOrder(uint value) { }

	public void set_StartActive(uint value) { }

	public void set_StartTime(Timestamp value) { }

	public void set_Title(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

