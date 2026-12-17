namespace BlackDeck.Feature.BillingService;

public enum PurchaseProcessStatus
{
	NotStarted = 0,
	Purchasing = 1,
	Purchased = 2,
	Pending = 3,
	Validating = 4,
	Validated = 5,
	Confirming = 6,
	Confirmed = 7,
	Cancelled = 8,
	Error = 9,
}

