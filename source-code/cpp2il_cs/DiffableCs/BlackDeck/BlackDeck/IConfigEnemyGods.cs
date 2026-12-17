namespace BlackDeck;

[NullableContext(1)]
public interface IConfigEnemyGods
{

	public IReadOnlyList<IStageCardsConfig> EnemyCards
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IStageCardsConfig> get_EnemyCards() { }

}

