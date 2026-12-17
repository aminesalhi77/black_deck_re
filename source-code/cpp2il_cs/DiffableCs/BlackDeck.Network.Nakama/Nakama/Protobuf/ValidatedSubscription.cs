namespace Nakama.Protobuf;

[DebuggerDisplay("{ToString(),nq}")]
public sealed class ValidatedSubscription : IMessage<ValidatedSubscription>, IMessage, IEquatable<ValidatedSubscription>, IDeepCloneable<ValidatedSubscription>, IBufferMessage, IApiValidatedSubscription
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ValidatedSubscription <.cctor>b__101_0() { }

	}

	private static readonly MessageParser<ValidatedSubscription> _parser; //Field offset: 0x0
	public const int ProviderResponseFieldNumber = 11; //Field offset: 0x0
	public const int EnvironmentFieldNumber = 8; //Field offset: 0x0
	public const int ProviderNotificationFieldNumber = 12; //Field offset: 0x0
	public const int UpdateTimeFieldNumber = 7; //Field offset: 0x0
	public const int ActiveFieldNumber = 13; //Field offset: 0x0
	public const int CreateTimeFieldNumber = 6; //Field offset: 0x0
	public const int PurchaseTimeFieldNumber = 5; //Field offset: 0x0
	public const int ExpiryTimeFieldNumber = 9; //Field offset: 0x0
	public const int RefundTimeFieldNumber = 10; //Field offset: 0x0
	public const int OriginalTransactionIdFieldNumber = 3; //Field offset: 0x0
	public const int ProductIdFieldNumber = 2; //Field offset: 0x0
	public const int UserIdFieldNumber = 1; //Field offset: 0x0
	public const int StoreFieldNumber = 4; //Field offset: 0x0
	private UnknownFieldSet _unknownFields; //Field offset: 0x10
	private string userId_; //Field offset: 0x18
	private string productId_; //Field offset: 0x20
	private string originalTransactionId_; //Field offset: 0x28
	private StoreProvider store_; //Field offset: 0x30
	private Timestamp purchaseTime_; //Field offset: 0x38
	private Timestamp createTime_; //Field offset: 0x40
	private Timestamp updateTime_; //Field offset: 0x48
	private StoreEnvironment environment_; //Field offset: 0x50
	private Timestamp expiryTime_; //Field offset: 0x58
	private Timestamp refundTime_; //Field offset: 0x60
	private string providerResponse_; //Field offset: 0x68
	private string providerNotification_; //Field offset: 0x70
	private bool active_; //Field offset: 0x78

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Active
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
	public StoreEnvironment Environment
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Timestamp ExpiryTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[Nullable(1)]
	private override string Nakama.IApiValidatedSubscription.CreateTime
	{
		[NullableContext(1)]
		private get { } //Length: 12
	}

	private override ApiStoreEnvironment Nakama.IApiValidatedSubscription.Environment
	{
		private get { } //Length: 8
	}

	[Nullable(1)]
	private override string Nakama.IApiValidatedSubscription.ExpiryTime
	{
		[NullableContext(1)]
		private get { } //Length: 12
	}

	[Nullable(1)]
	private override string Nakama.IApiValidatedSubscription.PurchaseTime
	{
		[NullableContext(1)]
		private get { } //Length: 12
	}

	[Nullable(1)]
	private override string Nakama.IApiValidatedSubscription.RefundTime
	{
		[NullableContext(1)]
		private get { } //Length: 12
	}

	private override ApiStoreProvider Nakama.IApiValidatedSubscription.Store
	{
		private get { } //Length: 8
	}

	[Nullable(1)]
	private override string Nakama.IApiValidatedSubscription.UpdateTime
	{
		[NullableContext(1)]
		private get { } //Length: 12
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string OriginalTransactionId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ValidatedSubscription> Parser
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
	public override string ProductId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ProviderNotification
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ProviderResponse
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
	public StoreProvider Store
	{
		 get { } //Length: 8
		 set { } //Length: 8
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
	public override string UserId
	{
		 get { } //Length: 8
		 set { } //Length: 124
	}

	private static ValidatedSubscription() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidatedSubscription() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ValidatedSubscription(ValidatedSubscription other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int CalculateSize() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override ValidatedSubscription Clone() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(ValidatedSubscription other) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual bool Equals(object other) { }

	public override bool get_Active() { }

	public Timestamp get_CreateTime() { }

	public static MessageDescriptor get_Descriptor() { }

	public StoreEnvironment get_Environment() { }

	public Timestamp get_ExpiryTime() { }

	public override string get_OriginalTransactionId() { }

	public static MessageParser<ValidatedSubscription> get_Parser() { }

	public override string get_ProductId() { }

	public override string get_ProviderNotification() { }

	public override string get_ProviderResponse() { }

	public Timestamp get_PurchaseTime() { }

	public Timestamp get_RefundTime() { }

	public StoreProvider get_Store() { }

	public Timestamp get_UpdateTime() { }

	public override string get_UserId() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual int GetHashCode() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(CodedInputStream input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void MergeFrom(ValidatedSubscription other) { }

	[NullableContext(1)]
	private override string Nakama.IApiValidatedSubscription.get_CreateTime() { }

	private override ApiStoreEnvironment Nakama.IApiValidatedSubscription.get_Environment() { }

	[NullableContext(1)]
	private override string Nakama.IApiValidatedSubscription.get_ExpiryTime() { }

	[NullableContext(1)]
	private override string Nakama.IApiValidatedSubscription.get_PurchaseTime() { }

	[NullableContext(1)]
	private override string Nakama.IApiValidatedSubscription.get_RefundTime() { }

	private override ApiStoreProvider Nakama.IApiValidatedSubscription.get_Store() { }

	[NullableContext(1)]
	private override string Nakama.IApiValidatedSubscription.get_UpdateTime() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalMergeFrom(ref ParseContext input) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	private override void pb::Google.Protobuf.IBufferMessage.InternalWriteTo(ref WriteContext output) { }

	private override MessageDescriptor pb::Google.Protobuf.IMessage.get_Descriptor() { }

	public void set_Active(bool value) { }

	public void set_CreateTime(Timestamp value) { }

	public void set_Environment(StoreEnvironment value) { }

	public void set_ExpiryTime(Timestamp value) { }

	public void set_OriginalTransactionId(string value) { }

	public void set_ProductId(string value) { }

	public void set_ProviderNotification(string value) { }

	public void set_ProviderResponse(string value) { }

	public void set_PurchaseTime(Timestamp value) { }

	public void set_RefundTime(Timestamp value) { }

	public void set_Store(StoreProvider value) { }

	public void set_UpdateTime(Timestamp value) { }

	public void set_UserId(string value) { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public virtual string ToString() { }

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override void WriteTo(CodedOutputStream output) { }

}

