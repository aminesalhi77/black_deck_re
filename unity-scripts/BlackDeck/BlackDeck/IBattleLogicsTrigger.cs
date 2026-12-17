using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IBattleLogicsTrigger
{
	void ExecuteTrigger(IBattleCard targetCard, List<IBattleCard> cardsValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType);

	void ExecuteTrigger(List<IBattleCard> targetCards, IBattleCard cardValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType);

	List<IBattleCardEffect> PreExecuteTrigger(IBattleCard targetCard, List<IBattleCard> cardsValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType);

	List<IBattleCardEffect> PreExecuteTrigger(List<IBattleCard> targetCards, IBattleCard cardValue, BigNumber triggerValue, ConfigEnums.AbilityTriggerType triggerType);

	void ExecuteTriggerOnStatic(IBattleCard targetCard = null);

	void ExecuteTriggerOnSpawn(IBattleCard targetCard);

	void ExecuteTriggerOnStartBattle();

	void ExecuteTriggerOnCardDamage(IBattleCard targetCard, IBattleCardEffect effect, BigNumber overFlowValue);

	UniTask ExecuteTriggerOnCardParry(IBattleCard targetCard, IBattleCardEffect effect, BigNumber triggerValue);

	void ExecuteTriggerOnShieldBreak(IBattleCard targetCard, bool isPenetrated);

	void ExecuteTriggerOnTransformation(IBattleCard targetCard);

	void ExecuteTriggerOnPhaseIn(IBattleCard targetCard);

	void ExecuteTriggerOnCardDeath(IBattleCard targetCard, IReadOnlyList<IBattleCardEffect> effects, bool exile, ref bool deadTriggerExecuted);

	void ExecuteTriggerOnCreate(IBattleCard targetCard);

	void ExecuteTriggerOnTrigger(IBattleCardEffect effect);

	void ExecuteTriggerOnDistribute(IBattleCardAbilityBase ability);

	void ExecuteTriggerOnReincarnate(IBattleCard targetCard);

	void ExecuteUpdateCardsState(IBattleCard removeCard);

	void ExecuteChainDamage(IBattleCard attackCard, IBattleCard targetCard, bool isFirst, IBattleCardEffect previousEffect);
}
