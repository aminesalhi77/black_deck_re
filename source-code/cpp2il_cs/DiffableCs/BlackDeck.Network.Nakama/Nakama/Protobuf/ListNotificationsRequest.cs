namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ListNotificationsRequest : IMessage<ListNotificationsRequest>, IMessage, IEquatable<ListNotificationsRequest>, IDeepCloneable<ListNotificationsRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ListNotificationsRequest <.cctor>b__33_0() { }

	}

	private static readonly MessageParser<ListNotificationsRequest> _parser; //Field offset: 0x0
	public const int LimitFieldNumber = 1; //Field offset: 0x0
	public const int CacheableCursorFieldNumber = 2; //Field offset: 0x0
	private static readonly FieldCodec<Nullable`1<Int32>> _single_limit_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private Nullable<Int32> limit_; //Field offset: 0x18
	private string cacheableCursor_; //Field offset: 0x20

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string CacheableCursor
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
	public Nullable<Int32> Limit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ListNotificationsRequest> Parser
	{
		 get { } //Length: 88
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override MessageDescriptor pb::Google.Protobuf.IMessage.Descriptor
	{
		private get { } //Length: 76
	}

	private static ListNotificationsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListNotificationsRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ListNotificationsRequest(ListNotificationsRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ListNotificationsRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ListNotificationsRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public string get_CacheableCursor() { }

	public static MessageDescriptor get_Descriptor() { }

	public Nullable<Int32> get_Limit() { }

	public static MessageParser<ListNotificationsRequest> get_Parser() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ListNotificationsRequest other) { }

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

	public void set_CacheableCursor(string value) { }

	public void set_Limit(Nullable<Int32> value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

