namespace BlackDeck;

public class AddOfferResult : BaseResult
{
	[Nullable(1)]
	public IDataOfferActive OfferData; //Field offset: 0x18

	public AddOfferResult() { }

}

