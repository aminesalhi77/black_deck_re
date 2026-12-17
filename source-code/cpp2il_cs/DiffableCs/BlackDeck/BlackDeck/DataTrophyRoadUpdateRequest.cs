namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataTrophyRoadUpdateRequest : BaseRequest<DataTrophyRoadUpdateRequest, DataTrophyRoadUpdateRequestResult>
{
	public string TrophyRoadId; //Field offset: 0x48
	public string SoftCurrencyId; //Field offset: 0x50
	public int Count; //Field offset: 0x58

	public DataTrophyRoadUpdateRequest(string trophyRoadId, string softCurrencyId, int count) { }

}

