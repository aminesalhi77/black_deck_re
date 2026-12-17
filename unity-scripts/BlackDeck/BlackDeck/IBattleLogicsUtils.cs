using System.Collections.Generic;

namespace BlackDeck;

public interface IBattleLogicsUtils
{
	string SummonedTag { get; }

	string TransformedTag { get; }

	string HealthyTag { get; }

	string DamagedTag { get; }

	string SkipBossShieldCheckTag { get; }

	string SkipStealthCheckTag { get; }

	string SummonForAllyTag { get; }

	string SummonForEnemyTag { get; }

	string DyingTag { get; }

	string IgnoreBossShieldTag { get; }

	string PreserveOnReincarnateTag { get; }

	string ReincarnatingTag { get; }

	string GuildBossEnrageEffectTag { get; }

	int MinCriticalDamagePercent { get; }

	bool IsNeedRetaliate(IBattleCard attackCard, IBattleCard targetCard);

	bool IsNeedCombineEffect(ConfigEnums.AbilityType type);

	bool IsNeedDeliveryEffect(ConfigEnums.AbilityType type);

	(ConfigEnums.AttackPattern, int) GetAttackPatternAndTargetCount(IBattleCard attackCard);

	bool IsMatchesTag(List<string> where, string targetTag);

	bool IsMatchesTags(List<string> where, IReadOnlyList<IAbilitiesTargetTags> targetTags);
}
