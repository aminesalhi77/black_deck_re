namespace SayKitInternal;

public enum SKBillingErrorType
{
	Unknown = 0,
	ServerValidation = 1,
	NoInternet = 2,
	UserCancelled = 3,
	EmptyProductIds = 4,
	MissingPaymentProvider = 5,
	PurchaseInProgress = 6,
	PurchaseIsPending = 7,
	ProductAlreadyBought = 8,
	ItemAlreadyOwned = 9,
	NotOwned = 10,
	PaymentInterrupted = 11,
	BadDeepLinkParameters = 12,
	MissingWebPageURL = 13,
	OffstoreWebPageURLMissing = 14,
	WebPageEmptyResponse = 15,
	OffstoreWebPageEmptyResponse = 16,
	WebPageBadResponse = 17,
	OffstoreWebPageBadResponse = 18,
	Redirect = 19,
	ProductNotSupported = 20,
	GoogleServiceDisconnected = 21,
}

