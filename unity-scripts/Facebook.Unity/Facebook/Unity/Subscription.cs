using System;
using System.Collections.Generic;

namespace Facebook.Unity;

public class Subscription
{
	public DateTime DeactivationTime { get; private set; }

	public bool IsEntitlementActive { get; private set; }

	public DateTime PeriodStartTime { get; private set; }

	public DateTime PeriodEndTime { get; private set; }

	public string ProductID { get; private set; }

	public string PurchasePlatform { get; private set; }

	public CurrencyAmount PurchasePrice { get; private set; }

	public DateTime PurchaseTime { get; private set; }

	public string PurchaseToken { get; private set; }

	public string SignedRequest { get; private set; }

	public string Status { get; private set; }

	public string SubscriptionTerm { get; private set; }

	internal Subscription(long deactivationTime, bool isEntitlementActive, long periodStartTime, long periodEndTime, string productID, string purchasePlatform, IDictionary<string, object> purchasePrice, long purchaseTime, string purchaseToken, string signedRequest, string status, string subscriptionTerm)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
