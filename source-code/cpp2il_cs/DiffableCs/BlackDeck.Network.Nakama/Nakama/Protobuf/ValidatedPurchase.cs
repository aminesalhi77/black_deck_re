namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ValidatedPurchase : IMessage<ValidatedPurchase>, IMessage, IEquatable<ValidatedPurchase>, IDeepCloneable<ValidatedPurchase>, IBufferMessage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ValidatedPurchase <.cctor>b__77_0() { }

	}

	private static readonly MessageParser<ValidatedPurchase> _parser; //Field offset: 0x0
	public const int UpdateTimeFieldNumber = 7; //Field offset: 0x0
	public const int EnvironmentFieldNumber = 10; //Field offset: 0x0
	public const int CreateTimeFieldNumber = 6; //Field offset: 0x0
	public const int SeenBeforeFieldNumber = 11; //Field offset: 0x0
	public const int PurchaseTimeFieldNumber = 5; //Field offset: 0x0
	public const int ProviderResponseFieldNumber = 9; //Field offset: 0x0
	public const int StoreFieldNumber = 4; //Field offset: 0x0
	public const int TransactionIdFieldNumber = 3; //Field offset: 0x0
	public const int ProductIdFieldNumber = 2; //Field offset: 0x0
	public const int UserIdFieldNumber = 1; //Field offset: 0x0
	public const int RefundTimeFieldNumber = 8; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string userId_; //Field offset: 0x18
	private string productId_; //Field offset: 0x20
	private string transactionId_; //Field offset: 0x28
	private StoreProvider store_; //Field offset: 0x30
	private Timestamp purchaseTime_; //Field offset: 0x38
	private Timestamp createTime_; //Field offset: 0x40
	private Timestamp updateTime_; //Field offset: 0x48
	private Timestamp refundTime_; //Field offset: 0x50
	private string providerResponse_; //Field offset: 0x58
	private StoreEnvironment environment_; //Field offset: 0x60
	private bool seenBefore_; //Field offset: 0x64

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
	public StoreEnvironment Environment
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ValidatedPurchase> Parser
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
	public string ProductId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ProviderResponse
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp PurchaseTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp RefundTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SeenBefore
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StoreProvider Store
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TransactionId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp UpdateTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string UserId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static ValidatedPurchase() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidatedPurchase() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidatedPurchase(ValidatedPurchase other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ValidatedPurchase Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ValidatedPurchase other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public Timestamp get_CreateTime() { }

	public static MessageDescriptor get_Descriptor() { }

	public StoreEnvironment get_Environment() { }

	public static MessageParser<ValidatedPurchase> get_Parser() { }

	public string get_ProductId() { }

	public string get_ProviderResponse() { }

	public Timestamp get_PurchaseTime() { }

	public Timestamp get_RefundTime() { }

	public bool get_SeenBefore() { }

	public StoreProvider get_Store() { }

	public string get_TransactionId() { }

	public Timestamp get_UpdateTime() { }

	public string get_UserId() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ValidatedPurchase other) { }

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

	public void set_CreateTime(Timestamp value) { }

	public void set_Environment(StoreEnvironment value) { }

	public void set_ProductId(string value) { }

	public void set_ProviderResponse(string value) { }

	public void set_PurchaseTime(Timestamp value) { }

	public void set_RefundTime(Timestamp value) { }

	public void set_SeenBefore(bool value) { }

	public void set_Store(StoreProvider value) { }

	public void set_TransactionId(string value) { }

	public void set_UpdateTime(Timestamp value) { }

	public void set_UserId(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

