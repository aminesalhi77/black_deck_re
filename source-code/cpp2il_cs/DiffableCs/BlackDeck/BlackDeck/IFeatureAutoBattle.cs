namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureAutoBattle : IFeature
{

	public UniTask<ILogAutoBattle> StartBattle(bool isUi, IEnumerable<IDataModelCard> playerCards, IConfigGuildBoss guildBoss, IConfigGuildBossDifficulty guildBossDifficulty) { }

	public UniTask<ILogAutoBattle> StartBattle(bool isUi, GameMode gameMode, IEnumerable<IDataModelCard> playerCards, IEnumerable<IDataModelCard> enemyCards) { }

	public UniTask<ILogAutoBattle> StartBattle(bool isUi, GameMode gameMode, IEnumerable<IDataModelCard> playerCards, IReadOnlyList<IDeckCard> enemyCards) { }

	public UniTask<ILogAutoBattle> StartBattle(bool isUi, GameMode gameMode, IReadOnlyList<IDeckCard> playerCards, IReadOnlyList<IDeckCard> enemyCards) { }

}

