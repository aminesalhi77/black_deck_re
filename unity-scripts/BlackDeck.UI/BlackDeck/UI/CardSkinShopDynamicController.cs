namespace BlackDeck.UI;

public class CardSkinShopDynamicController : ICustomCellSize
{
	public IDataOfferActive? Offer { get; }

	public bool IsTitle { get; }

	public bool IsTitleFilter { get; }

	public bool IsTitleFilterBorder { get; }

	public float CellSize { get; }

	public CardSkinShopDynamicController(CardSkinShopDynamicView cardSkinShopDynamicView, IDataOfferActive? offer, bool isTitle = false, bool isTitleFilter = false, bool isTitleFilterBorder = false)
	{
	}
}
