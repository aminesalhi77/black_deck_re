namespace BlackDeck;

[NullableContext(1)]
public interface IBattleLogicsTrigger
{

	public void ExecuteChainDamage(IBattleCard attackCard, IBattleCard targetCard, bool isFirst, IBattleCardEffect previousEffect) { }

	public void ExecuteTrigger(IBattleCard targetCard, List<IBattleCard> cardsValue, BigNumber triggerValue, AbilityTriggerType triggerType) { }

	public void ExecuteTrigger(List<IBattleCard> targetCards, IBattleCard cardValue, BigNumber triggerValue, AbilityTriggerType triggerType) { }

	public void ExecuteTriggerOnCardDamage(IBattleCard targetCard, IBattleCardEffect effect, BigNumber overFlowValue) { }

	public void ExecuteTriggerOnCardDeath(IBattleCard targetCard, IReadOnlyList<IBattleCardEffect> effects, bool exile, ref bool deadTriggerExecuted) { }

	public UniTask ExecuteTriggerOnCardParry(IBattleCard targetCard, IBattleCardEffect effect, BigNumber triggerValue) { }

	public void ExecuteTriggerOnCreate(IBattleCard targetCard) { }

	public void ExecuteTriggerOnDistribute(IBattleCardAbilityBase ability) { }

	public void ExecuteTriggerOnPhaseIn(IBattleCard targetCard) { }

	public void ExecuteTriggerOnReincarnate(IBattleCard targetCard) { }

	public void ExecuteTriggerOnShieldBreak(IBattleCard targetCard, bool isPenetrated) { }

	public void ExecuteTriggerOnSpawn(IBattleCard targetCard) { }

	public void ExecuteTriggerOnStartBattle() { }

	public void ExecuteTriggerOnStatic(IBattleCard targetCard = null) { }

	public void ExecuteTriggerOnTransformation(IBattleCard targetCard) { }

	public void ExecuteTriggerOnTrigger(IBattleCardEffect effect) { }

	public void ExecuteUpdateCardsState(IBattleCard removeCard) { }

	public List<IBattleCardEffect> PreExecuteTrigger(List<IBattleCard> targetCards, IBattleCard cardValue, BigNumber triggerValue, AbilityTriggerType triggerType) { }

	public List<IBattleCardEffect> PreExecuteTrigger(IBattleCard targetCard, List<IBattleCard> cardsValue, BigNumber triggerValue, AbilityTriggerType triggerType) { }

}

