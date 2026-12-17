namespace BlackDeck;

public sealed class DataResultGuildBossFinishBattle : BaseResult
{
	[Nullable(1)]
	public Dictionary<String, ICardLevelProgress> CardProgresses; //Field offset: 0x18

	public DataResultGuildBossFinishBattle() { }

}

