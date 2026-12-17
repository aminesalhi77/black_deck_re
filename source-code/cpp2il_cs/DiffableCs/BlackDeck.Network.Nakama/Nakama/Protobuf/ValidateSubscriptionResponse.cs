namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ValidateSubscriptionResponse : IMessage<ValidateSubscriptionResponse>, IMessage, IEquatable<ValidateSubscriptionResponse>, IDeepCloneable<ValidateSubscriptionResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ValidateSubscriptionResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ValidateSubscriptionResponse> _parser; //Field offset: 0x0
	public const int ValidatedSubscriptionFieldNumber = 1; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private ValidatedSubscription validatedSubscription_; //Field offset: 0x18

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ValidateSubscriptionResponse> Parser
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
	public ValidatedSubscription ValidatedSubscription
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static ValidateSubscriptionResponse() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidateSubscriptionResponse() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidateSubscriptionResponse(ValidateSubscriptionResponse other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ValidateSubscriptionResponse Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ValidateSubscriptionResponse other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ValidateSubscriptionResponse> get_Parser() { }

	public ValidatedSubscription get_ValidatedSubscription() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ValidateSubscriptionResponse other) { }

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

	public void set_ValidatedSubscription(ValidatedSubscription value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

