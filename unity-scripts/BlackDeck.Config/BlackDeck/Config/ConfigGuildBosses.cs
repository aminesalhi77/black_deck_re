using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuildBosses", menuName = "ScriptableObject/Guilds/GuildBoss/ConfigGuildBosses", order = 104)]
public class ConfigGuildBosses : BaseConfig, IConfigGuildBosses, IAutoConfigurable
{
	[SerializeField]
	private List<ConfigGuildBoss> bosses;

	[SerializeField]
	private List<ConfigGuildBossUpgradeAfterBattle> upgradeAfterBattle;

	[SerializeField]
	private int energyCost;

	[SerializeField]
	private int energyCup;

	[SerializeField]
	private int energyRegenBaseValue;

	private Dictionary<ConfigEnums.GuildBossType, ConfigGuildBoss> _bossesCache;

	private Dictionary<ConfigEnums.GuildBossDifficulty, DataCardUpgradeAfterBattleConfig> _upgradeAfterBattleCache;

	public IReadOnlyList<ConfigGuildBoss> Bosses => null;

	public IReadOnlyList<IConfigGuildBoss> GuildBosses => null;

	public int EnergyCost => 0;

	public int EnergyCup => 0;

	public int EnergyRegenBaseValue => 0;

	public IConfigGuildBoss? GetGuildBoss(ConfigEnums.GuildBossType guildBossType)
	{
		return null;
	}

	public IDataCardUpgradeAfterBattleConfig GetUpgradeAfterBattle(ConfigEnums.GuildBossDifficulty difficulty)
	{
		return null;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
