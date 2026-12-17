namespace BlackDeck;

public sealed class DungeonsStartBattleRequest : BaseRequest<DungeonsStartBattleRequest, DungeonsStartBattleResult>
{
	public string DungeonID;

	public int DungeonLevel;
}
