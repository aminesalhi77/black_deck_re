using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGuildBossUpgradeAfterBattle
{
	[SerializeField]
	private ConfigEnums.GuildBossDifficulty difficulty;

	[SerializeField]
	private DataCardUpgradeAfterBattleConfig upgradeAfterBattle;

	public ConfigEnums.GuildBossDifficulty Difficulty => ConfigEnums.GuildBossDifficulty.None;

	public DataCardUpgradeAfterBattleConfig UpgradeAfterBattle => null;
}
