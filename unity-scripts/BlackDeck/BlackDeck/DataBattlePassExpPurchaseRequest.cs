using Newtonsoft.Json;

namespace BlackDeck;

public class DataBattlePassExpPurchaseRequest : BaseRequest<DataBattlePassExpPurchaseRequest, DataBattlePassExpPurchaseRequestResult>
{
	public string BattlePassId;

	public int Price;

	public int ExpCount;

	public bool IsAdTicket;

	[JsonConstructor]
	public DataBattlePassExpPurchaseRequest()
	{
	}

	public DataBattlePassExpPurchaseRequest(string battlePassId, int price, int expCount, bool isAdTicket)
	{
	}
}
