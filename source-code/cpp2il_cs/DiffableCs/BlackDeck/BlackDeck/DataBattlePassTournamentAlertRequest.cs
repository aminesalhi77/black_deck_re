namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataBattlePassTournamentAlertRequest : BaseRequest<DataBattlePassTournamentAlertRequest, DataBattlePassTournamentAlertRequestResult>
{
	public string BattlePassId; //Field offset: 0x48

	[JsonConstructor]
	public DataBattlePassTournamentAlertRequest() { }

	public DataBattlePassTournamentAlertRequest(string battlePassId) { }

}

