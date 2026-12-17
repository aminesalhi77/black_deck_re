namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public struct AutoBattleConfig
{
	public bool isUi; //Field offset: 0x0
	public GameMode gameMode; //Field offset: 0x4
	public IConfigGuildBoss guildBoss; //Field offset: 0x8
	public IConfigGuildBossDifficulty guildBossDifficulty; //Field offset: 0x10
	public IEnumerable<IDataModelCard> playerCards; //Field offset: 0x18
	public IEnumerable<IDataModelCard> enemiesCards; //Field offset: 0x20

}

