namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuildBosses
{

	public int EnergyCost
	{
		 get { } //Length: 0
	}

	public int EnergyCup
	{
		 get { } //Length: 0
	}

	public int EnergyRegenBaseValue
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigGuildBoss> GuildBosses
	{
		 get { } //Length: 0
	}

	public int get_EnergyCost() { }

	public int get_EnergyCup() { }

	public int get_EnergyRegenBaseValue() { }

	public IReadOnlyList<IConfigGuildBoss> get_GuildBosses() { }

	[NullableContext(2)]
	public IConfigGuildBoss GetGuildBoss(GuildBossType guildBossType) { }

	public IDataCardUpgradeAfterBattleConfig GetUpgradeAfterBattle(GuildBossDifficulty difficulty) { }

}

