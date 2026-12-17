namespace BlackDeck;

public class DataTrophyRoadUpdateRequest : BaseRequest<DataTrophyRoadUpdateRequest, DataTrophyRoadUpdateRequestResult>
{
	public string TrophyRoadId;

	public string SoftCurrencyId;

	public int Count;

	public DataTrophyRoadUpdateRequest(string trophyRoadId, string softCurrencyId, int count)
	{
	}
}
