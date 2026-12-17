using System.Collections.Generic;

namespace BlackDeck.Battle;

public class BattleCardAbilityTransformation : BattleCardAbilityBase
{
	public BattleCardAbilityTransformation(IBattleCard owner, IBattleCard source, IConfigAbilityBase config)
		: base(null, null, null)
	{
	}

	public override IBattleCardEffect GenerateEffect(IBattleCard targetCard, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards)
	{
		return null;
	}

	private bool TransformationAvailable(IBattleCard targetCard)
	{
		return false;
	}

	private bool CheckTransformation(IBattleCard card, IBattleCard targetCard)
	{
		return false;
	}

	private bool CheckTransformation(IBattleCard card, IConfigCard targetCard)
	{
		return false;
	}

	private bool IsMatchesTag(IReadOnlyList<string> where, string targetTag)
	{
		return false;
	}

	private bool TransformationAvailable(IBattleCard card, IBattleCard targetCard, string tag)
	{
		return false;
	}

	private bool TransformationAvailable(IBattleCard card, IConfigCard targetCard, string tag)
	{
		return false;
	}
}
