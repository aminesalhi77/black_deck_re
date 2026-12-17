namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ListMatchesRequest : IMessage<ListMatchesRequest>, IMessage, IEquatable<ListMatchesRequest>, IDeepCloneable<ListMatchesRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ListMatchesRequest <.cctor>b__58_0() { }

	}

	private static readonly MessageParser<ListMatchesRequest> _parser; //Field offset: 0x0
	public const int QueryFieldNumber = 6; //Field offset: 0x0
	public const int LimitFieldNumber = 1; //Field offset: 0x0
	public const int MaxSizeFieldNumber = 5; //Field offset: 0x0
	public const int AuthoritativeFieldNumber = 2; //Field offset: 0x0
	public const int MinSizeFieldNumber = 4; //Field offset: 0x0
	public const int LabelFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<Nullable`1<Int32>> _single_limit_codec; //Field offset: 0x8
	private static readonly FieldCodec<Nullable`1<Boolean>> _single_authoritative_codec; //Field offset: 0x10
	private static readonly FieldCodec<String> _single_label_codec; //Field offset: 0x18
	private static readonly FieldCodec<Nullable`1<Int32>> _single_minSize_codec; //Field offset: 0x20
	private static readonly FieldCodec<Nullable`1<Int32>> _single_maxSize_codec; //Field offset: 0x28
	private static readonly FieldCodec<String> _single_query_codec; //Field offset: 0x30
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Nullable<Int32> limit_; //Field offset: 0x18
	private Nullable<Boolean> authoritative_; //Field offset: 0x20
	private string label_; //Field offset: 0x28
	private Nullable<Int32> minSize_; //Field offset: 0x30
	private Nullable<Int32> maxSize_; //Field offset: 0x38
	private string query_; //Field offset: 0x40

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Nullable<Boolean> Authoritative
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
	public string Label
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Nullable<Int32> Limit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Nullable<Int32> MaxSize
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Nullable<Int32> MinSize
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ListMatchesRequest> Parser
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
	public string Query
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static ListMatchesRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListMatchesRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListMatchesRequest(ListMatchesRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ListMatchesRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ListMatchesRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public Nullable<Boolean> get_Authoritative() { }

	public static MessageDescriptor get_Descriptor() { }

	public string get_Label() { }

	public Nullable<Int32> get_Limit() { }

	public Nullable<Int32> get_MaxSize() { }

	public Nullable<Int32> get_MinSize() { }

	public static MessageParser<ListMatchesRequest> get_Parser() { }

	public string get_Query() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ListMatchesRequest other) { }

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

	public void set_Authoritative(Nullable<Boolean> value) { }

	public void set_Label(string value) { }

	public void set_Limit(Nullable<Int32> value) { }

	public void set_MaxSize(Nullable<Int32> value) { }

	public void set_MinSize(Nullable<Int32> value) { }

	public void set_Query(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

