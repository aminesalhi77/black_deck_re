namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataBattlePassExpPurchaseRequest : BaseRequest<DataBattlePassExpPurchaseRequest, DataBattlePassExpPurchaseRequestResult>
{
	public string BattlePassId; //Field offset: 0x48
	public int Price; //Field offset: 0x50
	public int ExpCount; //Field offset: 0x54
	public bool IsAdTicket; //Field offset: 0x58

	[JsonConstructor]
	public DataBattlePassExpPurchaseRequest() { }

	public DataBattlePassExpPurchaseRequest(string battlePassId, int price, int expCount, bool isAdTicket) { }

}

