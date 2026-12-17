namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class SubscriptionList : IMessage<SubscriptionList>, IMessage, IEquatable<SubscriptionList>, IDeepCloneable<SubscriptionList>, IBufferMessage, IApiSubscriptionList
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal SubscriptionList <.cctor>b__39_0() { }

	}

	private static readonly MessageParser<SubscriptionList> _parser; //Field offset: 0x0
	public const int ValidatedSubscriptionsFieldNumber = 1; //Field offset: 0x0
	public const int CursorFieldNumber = 2; //Field offset: 0x0
	public const int PrevCursorFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<ValidatedSubscription> _repeated_validatedSubscriptions_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ValidatedSubscription> validatedSubscriptions_; //Field offset: 0x18
	private string cursor_; //Field offset: 0x20
	private string prevCursor_; //Field offset: 0x28

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string Cursor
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

	[Nullable(1)]
	private override IEnumerable<IApiValidatedSubscription> Nakama.IApiSubscriptionList.ValidatedSubscriptions
	{
		[NullableContext(1)]
		private get { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SubscriptionList> Parser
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
	public override string PrevCursor
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ValidatedSubscription> ValidatedSubscriptions
	{
		 get { } //Length: 8
	}

	private static SubscriptionList() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SubscriptionList() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SubscriptionList(SubscriptionList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override SubscriptionList Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(SubscriptionList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public override string get_Cursor() { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<SubscriptionList> get_Parser() { }

	public override string get_PrevCursor() { }

	public RepeatedField<ValidatedSubscription> get_ValidatedSubscriptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(SubscriptionList other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[NullableContext(1)]
	private override IEnumerable<IApiValidatedSubscription> Nakama.IApiSubscriptionList.get_ValidatedSubscriptions() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Cursor(string value) { }

	public void set_PrevCursor(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

