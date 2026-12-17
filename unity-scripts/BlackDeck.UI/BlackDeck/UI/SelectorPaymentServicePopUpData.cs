namespace BlackDeck.UI;

public class SelectorPaymentServicePopUpData : WindowData
{
	public string ProductId { get; }

	public string? OfferId { get; }

	public string? Placement { get; }

	public IDataLootConfig Bonus { get; }

	public SelectorPaymentServicePopUpData(string productId, IDataLootConfig bonus, string? placement, string? offerId = null)
	{
	}
}
