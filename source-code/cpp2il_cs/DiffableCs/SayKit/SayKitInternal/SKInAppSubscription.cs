namespace SayKitInternal;

[Nullable(0)]
[NullableContext(1)]
[Preserve]
public class SKInAppSubscription
{
	[CompilerGenerated]
	private string <ProductId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <TransactionId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsActive>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <AutoRenewProductId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <Status>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private long <StartDate>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private long <ExpirationDate>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <IsTrial>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <GracePeriodEndDate>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <CancelReason>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <WasIntro>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private bool <WasTrial>k__BackingField; //Field offset: 0x61
	[CompilerGenerated]
	private string <SubscriptionGroupIdentifier>k__BackingField; //Field offset: 0x68

	[CanBeNull]
	[JsonProperty("autoRenewProductId")]
	public string AutoRenewProductId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("cancelReason")]
	public string CancelReason
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("expirationDate")]
	public long ExpirationDate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CanBeNull]
	[JsonProperty("gracePeriodEndDate")]
	public string GracePeriodEndDate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("isActive")]
	public bool IsActive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonProperty("isTrial")]
	public bool IsTrial
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonProperty("productId")]
	public string ProductId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("startDate")]
	public long StartDate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("status")]
	public string Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[CanBeNull]
	[JsonProperty("subscriptionGroupIdentifier")]
	public string SubscriptionGroupIdentifier
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("transactionId")]
	public string TransactionId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("wasIntro")]
	public bool WasIntro
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonProperty("wasTrial")]
	public bool WasTrial
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	[JsonConstructor]
	public SKInAppSubscription() { }

	[CompilerGenerated]
	public string get_AutoRenewProductId() { }

	[CompilerGenerated]
	public string get_CancelReason() { }

	[CompilerGenerated]
	public long get_ExpirationDate() { }

	[CompilerGenerated]
	public string get_GracePeriodEndDate() { }

	[CompilerGenerated]
	public bool get_IsActive() { }

	[CompilerGenerated]
	public bool get_IsTrial() { }

	[CompilerGenerated]
	public string get_ProductId() { }

	[CompilerGenerated]
	public long get_StartDate() { }

	[CompilerGenerated]
	public string get_Status() { }

	[CompilerGenerated]
	public string get_SubscriptionGroupIdentifier() { }

	[CompilerGenerated]
	public string get_TransactionId() { }

	[CompilerGenerated]
	public bool get_WasIntro() { }

	[CompilerGenerated]
	public bool get_WasTrial() { }

	[CompilerGenerated]
	public void set_AutoRenewProductId(string value) { }

	[CompilerGenerated]
	public void set_CancelReason(string value) { }

	[CompilerGenerated]
	public void set_ExpirationDate(long value) { }

	[CompilerGenerated]
	public void set_GracePeriodEndDate(string value) { }

	[CompilerGenerated]
	public void set_IsActive(bool value) { }

	[CompilerGenerated]
	public void set_IsTrial(bool value) { }

	[CompilerGenerated]
	public void set_ProductId(string value) { }

	[CompilerGenerated]
	public void set_StartDate(long value) { }

	[CompilerGenerated]
	public void set_Status(string value) { }

	[CompilerGenerated]
	public void set_SubscriptionGroupIdentifier(string value) { }

	[CompilerGenerated]
	public void set_TransactionId(string value) { }

	[CompilerGenerated]
	public void set_WasIntro(bool value) { }

	[CompilerGenerated]
	public void set_WasTrial(bool value) { }

}

