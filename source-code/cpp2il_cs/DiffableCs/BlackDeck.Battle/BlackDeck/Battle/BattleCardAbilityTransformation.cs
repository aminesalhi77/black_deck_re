namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardAbilityTransformation : BattleCardAbilityBase
{

	public BattleCardAbilityTransformation(IBattleCard owner, IBattleCard source, IConfigAbilityBase config) { }

	private bool CheckTransformation(IBattleCard card, IBattleCard targetCard) { }

	private bool CheckTransformation(IBattleCard card, IConfigCard targetCard) { }

	public virtual IBattleCardEffect GenerateEffect(IBattleCard targetCard, BigNumber triggerValue, AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards) { }

	private bool IsMatchesTag(IReadOnlyList<String> where, string targetTag) { }

	private bool TransformationAvailable(IBattleCard targetCard) { }

	private bool TransformationAvailable(IBattleCard card, IBattleCard targetCard, string tag) { }

	private bool TransformationAvailable(IBattleCard card, IConfigCard targetCard, string tag) { }

}

