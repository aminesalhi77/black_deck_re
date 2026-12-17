namespace Facebook.Unity;

public class Subscription
{
	[CompilerGenerated]
	private DateTime <DeactivationTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsEntitlementActive>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private DateTime <PeriodStartTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private DateTime <PeriodEndTime>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <ProductID>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <PurchasePlatform>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private CurrencyAmount <PurchasePrice>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private DateTime <PurchaseTime>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private string <PurchaseToken>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private string <SignedRequest>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private string <Status>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private string <SubscriptionTerm>k__BackingField; //Field offset: 0x68

	public private DateTime DeactivationTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private bool IsEntitlementActive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private DateTime PeriodEndTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private DateTime PeriodStartTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string ProductID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string PurchasePlatform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private CurrencyAmount PurchasePrice
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private DateTime PurchaseTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string PurchaseToken
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string SignedRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private string SubscriptionTerm
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal Subscription(long deactivationTime, bool isEntitlementActive, long periodStartTime, long periodEndTime, string productID, string purchasePlatform, IDictionary<String, Object> purchasePrice, long purchaseTime, string purchaseToken, string signedRequest, string status, string subscriptionTerm) { }

	[CompilerGenerated]
	public DateTime get_DeactivationTime() { }

	[CompilerGenerated]
	public bool get_IsEntitlementActive() { }

	[CompilerGenerated]
	public DateTime get_PeriodEndTime() { }

	[CompilerGenerated]
	public DateTime get_PeriodStartTime() { }

	[CompilerGenerated]
	public string get_ProductID() { }

	[CompilerGenerated]
	public string get_PurchasePlatform() { }

	[CompilerGenerated]
	public CurrencyAmount get_PurchasePrice() { }

	[CompilerGenerated]
	public DateTime get_PurchaseTime() { }

	[CompilerGenerated]
	public string get_PurchaseToken() { }

	[CompilerGenerated]
	public string get_SignedRequest() { }

	[CompilerGenerated]
	public string get_Status() { }

	[CompilerGenerated]
	public string get_SubscriptionTerm() { }

	[CompilerGenerated]
	private void set_DeactivationTime(DateTime value) { }

	[CompilerGenerated]
	private void set_IsEntitlementActive(bool value) { }

	[CompilerGenerated]
	private void set_PeriodEndTime(DateTime value) { }

	[CompilerGenerated]
	private void set_PeriodStartTime(DateTime value) { }

	[CompilerGenerated]
	private void set_ProductID(string value) { }

	[CompilerGenerated]
	private void set_PurchasePlatform(string value) { }

	[CompilerGenerated]
	private void set_PurchasePrice(CurrencyAmount value) { }

	[CompilerGenerated]
	private void set_PurchaseTime(DateTime value) { }

	[CompilerGenerated]
	private void set_PurchaseToken(string value) { }

	[CompilerGenerated]
	private void set_SignedRequest(string value) { }

	[CompilerGenerated]
	private void set_Status(string value) { }

	[CompilerGenerated]
	private void set_SubscriptionTerm(string value) { }

	public virtual string ToString() { }

}

