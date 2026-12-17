using System;
using System.Collections.Generic;

namespace Facebook.Unity;

public class Purchase
{
	public string DeveloperPayload { get; private set; }

	public bool IsConsumed { get; }

	public string PaymentActionType { get; private set; }

	public string PaymentID { get; private set; }

	public string ProductID { get; private set; }

	public string PurchasePlatform { get; private set; }

	public CurrencyAmount PurchasePrice { get; private set; }

	public DateTime PurchaseTime { get; private set; }

	public string PurchaseToken { get; private set; }

	public string SignedRequest { get; private set; }

	internal Purchase(string developerPayload, bool isConsumed, string paymentActionType, string paymentID, string productID, string purchasePlatform, IDictionary<string, object> purchasePrice, long purchaseTime, string purchaseToken, string signedRequest)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
