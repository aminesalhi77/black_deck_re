namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleCardAbilityResurrection : BattleCardAbilityBase
{

	public BattleCardAbilityResurrection(IBattleCard owner, IBattleCard source, IConfigAbilityBase config) { }

	[CompilerGenerated]
	[NullableContext(0)]
	private bool <GenerateEffect>b__1_0(IBattleCardEffect effect) { }

	public virtual IBattleCardEffect GenerateEffect(IBattleCard targetCard, BigNumber triggerValue, AbilityTriggerType triggerType, IReadOnlyList<IBattleCard> triggerCards) { }

}

