namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildBossUpgradeAfterBattle
{
	[SerializeField]
	private GuildBossDifficulty difficulty; //Field offset: 0x10
	[SerializeField]
	private DataCardUpgradeAfterBattleConfig upgradeAfterBattle; //Field offset: 0x18

	public GuildBossDifficulty Difficulty
	{
		 get { } //Length: 8
	}

	public DataCardUpgradeAfterBattleConfig UpgradeAfterBattle
	{
		 get { } //Length: 8
	}

	public ConfigGuildBossUpgradeAfterBattle() { }

	public GuildBossDifficulty get_Difficulty() { }

	public DataCardUpgradeAfterBattleConfig get_UpgradeAfterBattle() { }

}

