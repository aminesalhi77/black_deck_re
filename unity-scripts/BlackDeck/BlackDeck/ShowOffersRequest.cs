namespace BlackDeck;

public class ShowOffersRequest : BaseRequest<ShowOffersRequest, ShowOffersResult>
{
	public bool IsLogin;

	public bool IsShowXpBoostPopUp;

	public DataTypes.OfferDisplayArea DisplayArea;
}
