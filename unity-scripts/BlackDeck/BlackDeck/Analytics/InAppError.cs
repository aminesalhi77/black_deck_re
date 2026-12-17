namespace BlackDeck.Analytics;

public struct InAppError
{
	public string PaymentId;

	public decimal InAppPrice;

	public string InAppName;

	public string InAppCurrencyIsoCode;

	public string Error;

	public string OfferId;

	public bool SeenBefore;
}
