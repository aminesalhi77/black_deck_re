namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataBattlePassInitRequest : BaseRequest<DataBattlePassInitRequest, DataBattlePassInitRequestResult>
{
	public string BattlePassId; //Field offset: 0x48

	[JsonConstructor]
	public DataBattlePassInitRequest() { }

	public DataBattlePassInitRequest(string battlePassId) { }

}

