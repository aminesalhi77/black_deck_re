namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ValidatePurchaseResponse : IMessage<ValidatePurchaseResponse>, IMessage, IEquatable<ValidatePurchaseResponse>, IDeepCloneable<ValidatePurchaseResponse>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ValidatePurchaseResponse <.cctor>b__27_0() { }

	}

	private static readonly MessageParser<ValidatePurchaseResponse> _parser; //Field offset: 0x0
	public const int ValidatedPurchasesFieldNumber = 1; //Field offset: 0x0
	private static readonly FieldCodec<ValidatedPurchase> _repeated_validatedPurchases_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private readonly RepeatedField<ValidatedPurchase> validatedPurchases_; //Field offset: 0x18

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ValidatePurchaseResponse> Parser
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
	public RepeatedField<ValidatedPurchase> ValidatedPurchases
	{
		 get { } //Length: 8
	}

	private static ValidatePurchaseResponse() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidatePurchaseResponse() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidatePurchaseResponse(ValidatePurchaseResponse other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ValidatePurchaseResponse Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ValidatePurchaseResponse other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ValidatePurchaseResponse> get_Parser() { }

	public RepeatedField<ValidatedPurchase> get_ValidatedPurchases() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ValidatePurchaseResponse other) { }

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

