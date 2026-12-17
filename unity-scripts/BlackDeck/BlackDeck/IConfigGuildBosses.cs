using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigGuildBosses
{
	IReadOnlyList<IConfigGuildBoss> GuildBosses { get; }

	int EnergyCost { get; }

	int EnergyCup { get; }

	int EnergyRegenBaseValue { get; }

	IConfigGuildBoss? GetGuildBoss(ConfigEnums.GuildBossType guildBossType);

	IDataCardUpgradeAfterBattleConfig GetUpgradeAfterBattle(ConfigEnums.GuildBossDifficulty difficulty);
}
