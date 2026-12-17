namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarVictoryDefeatWindowData : VictoryDefeatWindowData
{
	public string WarId; //Field offset: 0x60
	[CompilerGenerated]
	private readonly List<IDeckCard> <EnemyDeckCards>k__BackingField; //Field offset: 0x68

	public List<IDeckCard> EnemyDeckCards
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GuildWarVictoryDefeatWindowData(bool isVictory, string warId, List<IDeckCard> enemyDeckCards, Dictionary<String, ICardLevelProgress> cardProgresses) { }

	[CompilerGenerated]
	public List<IDeckCard> get_EnemyDeckCards() { }

}

