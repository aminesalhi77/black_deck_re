namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ValidatePurchaseHuaweiRequest : IMessage<ValidatePurchaseHuaweiRequest>, IMessage, IEquatable<ValidatePurchaseHuaweiRequest>, IDeepCloneable<ValidatePurchaseHuaweiRequest>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ValidatePurchaseHuaweiRequest <.cctor>b__38_0() { }

	}

	private static readonly MessageParser<ValidatePurchaseHuaweiRequest> _parser; //Field offset: 0x0
	public const int PurchaseFieldNumber = 1; //Field offset: 0x0
	public const int SignatureFieldNumber = 2; //Field offset: 0x0
	public const int PersistFieldNumber = 3; //Field offset: 0x0
	private static readonly FieldCodec<Nullable`1<Boolean>> _single_persist_codec; //Field offset: 0x8
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string purchase_; //Field offset: 0x18
	private string signature_; //Field offset: 0x20
	private Nullable<Boolean> persist_; //Field offset: 0x28

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor
	{
		 get { } //Length: 260
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ValidatePurchaseHuaweiRequest> Parser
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
	public Nullable<Boolean> Persist
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Purchase
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Signature
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static ValidatePurchaseHuaweiRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidatePurchaseHuaweiRequest() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidatePurchaseHuaweiRequest(ValidatePurchaseHuaweiRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ValidatePurchaseHuaweiRequest Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ValidatePurchaseHuaweiRequest other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public static MessageDescriptor get_Descriptor() { }

	public static MessageParser<ValidatePurchaseHuaweiRequest> get_Parser() { }

	public Nullable<Boolean> get_Persist() { }

	public string get_Purchase() { }

	public string get_Signature() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ValidatePurchaseHuaweiRequest other) { }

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

	public void set_Persist(Nullable<Boolean> value) { }

	public void set_Purchase(string value) { }

	public void set_Signature(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

