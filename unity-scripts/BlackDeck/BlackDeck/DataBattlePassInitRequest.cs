using Newtonsoft.Json;

namespace BlackDeck;

public class DataBattlePassInitRequest : BaseRequest<DataBattlePassInitRequest, DataBattlePassInitRequestResult>
{
	public string BattlePassId;

	[JsonConstructor]
	public DataBattlePassInitRequest()
	{
	}

	public DataBattlePassInitRequest(string battlePassId)
	{
	}
}
