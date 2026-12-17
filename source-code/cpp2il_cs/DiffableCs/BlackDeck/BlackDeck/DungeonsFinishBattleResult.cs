namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class DungeonsFinishBattleResult : BaseResult
{
	public Dictionary<String, ICardLevelProgress> CardProgresses; //Field offset: 0x18
	public IReadOnlyList<IDataModelItem> Rewards; //Field offset: 0x20

	public DungeonsFinishBattleResult() { }

}

