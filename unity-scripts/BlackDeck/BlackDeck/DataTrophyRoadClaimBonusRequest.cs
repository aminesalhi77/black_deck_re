namespace BlackDeck;

public class DataTrophyRoadClaimBonusRequest : BaseRequest<DataTrophyRoadClaimBonusRequest, DataTrophyRoadClaimBonusRequestResult>
{
	public string EventId { get; private set; }

	public DataTrophyRoadClaimBonusRequest(string eventId)
	{
	}
}
