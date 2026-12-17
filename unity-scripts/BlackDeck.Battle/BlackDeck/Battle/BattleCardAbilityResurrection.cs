using System.Collections.Generic;

namespace BlackDeck.Battle;

public class BattleCardAbilityResurrection : BattleCardAbilityBase
{
	public BattleCardAbilityResurrection(IBattleCard owner, IBattleCard source, IConfigAbilityBase config)
		: base(null, null, null)
	{
	}

	public override IBattleCardEffect GenerateEffect(IBattleCard targetCard, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards)
	{
		return null;
	}
}
