namespace BlackDeck.UI;

public class OfferItem : GameItem
{

	public OfferItem() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	[NullableContext(1)]
	public void Setup(IDataModelItem inItem) { }

	public virtual void ShowInfo(CardInfoPage page = -1) { }

}

