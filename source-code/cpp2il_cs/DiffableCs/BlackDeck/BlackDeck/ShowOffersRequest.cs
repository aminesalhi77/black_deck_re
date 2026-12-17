namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public class ShowOffersRequest : BaseRequest<ShowOffersRequest, ShowOffersResult>
{
	public bool IsLogin; //Field offset: 0x48
	public bool IsShowXpBoostPopUp; //Field offset: 0x49
	public OfferDisplayArea DisplayArea; //Field offset: 0x4C

	public ShowOffersRequest() { }

}

