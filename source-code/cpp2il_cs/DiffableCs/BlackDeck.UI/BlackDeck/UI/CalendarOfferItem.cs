namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CalendarOfferItem : OfferItem
{
	[SerializeField]
	private GameObject checkState; //Field offset: 0x158
	[SerializeField]
	private GameObject disableState; //Field offset: 0x160

	public CalendarOfferItem() { }

	private void SetCheckState(bool isCheckState) { }

	public void Setup(IDataModelItem inItem, bool isCheckState) { }

}

