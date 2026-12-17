namespace BlackDeck;

public class CheatAddLootRequest : BaseRequest<CheatAddLootRequest, CheatAddLootResult>
{
	public int Limit;

	public ConfigEnums.LootMode Mode;

	public string A;

	public int B;

	public int C;
}
