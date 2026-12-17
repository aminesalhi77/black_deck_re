using Newtonsoft.Json;

namespace BlackDeck;

public class DataBattlePassTournamentAlertRequest : BaseRequest<DataBattlePassTournamentAlertRequest, DataBattlePassTournamentAlertRequestResult>
{
	public string BattlePassId;

	[JsonConstructor]
	public DataBattlePassTournamentAlertRequest()
	{
	}

	public DataBattlePassTournamentAlertRequest(string battlePassId)
	{
	}
}
