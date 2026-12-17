namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class Match : IMessage<Match>, IMessage, IEquatable<Match>, IDeepCloneable<Match>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal Match <.cctor>b__53_0() { }

	}

	private static readonly MessageParser<Match> _parser; //Field offset: 0x0
	public const int MatchIdFieldNumber = 1; //Field offset: 0x0
	public const int AuthoritativeFieldNumber = 2; //Field offset: 0x0
	public const int LabelFieldNumber = 3; //Field offset: 0x0
	public const int SizeFieldNumber = 4; //Field offset: 0x0
	public const int TickRateFieldNumber = 5; //Field offset: 0x0
	public const int HandlerNameFieldNumber = 6; //Field offset: 0x0
	private static readonly FieldCodec<String> _single_label_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string matchId_; //Field offset: 0x18
	private bool authoritative_; //Field offset: 0x20
	private string label_; //Field offset: 0x28
	private int size_; //Field offset: 0x30
	private int tickRate_; //Field offset: 0x34
	private string handlerName_; //Field offset: 0x38

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Authoritative
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string HandlerName
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Label
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MatchId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<Match> Parser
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
	public int Size
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TickRate
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static Match() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Match() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Match(Match other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override Match Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(Match other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public bool get_Authoritative() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_HandlerName() { }

	public string get_Label() { }

	public string get_MatchId() { }

	public static MessageParser<Match> get_Parser() { }

	public int get_Size() { }

	public int get_TickRate() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(Match other) { }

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

	public void set_HandlerName(string value) { }

	public void set_Label(string value) { }

	public void set_MatchId(string value) { }

	public void set_Size(int value) { }

	public void set_TickRate(int value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

