namespace BlackDeck;

public sealed class DungeonsStartBattleResult : BaseResult
{
	[Nullable(1)]
	public IReadOnlyList<IDataModelItem> Loot; //Field offset: 0x18

	public DungeonsStartBattleResult() { }

}

