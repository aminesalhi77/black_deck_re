namespace BlackDeck;

[NullableContext(1)]
public interface IBattleLogicsDelivery
{

	public void AddEffect(IBattleCard targetCard, IBattleCard ownerCard, List<IBattleCardEffect> effects, bool isRetaliate = false) { }

	public void DeliveryChainDamageEffect(List<IBattleCardEffect> cardEffects, IBattleCard fxStartPosCard = null) { }

	public UniTask DeliveryEffectStart(List<IBattleCardEffect> effects) { }

	public void Reset() { }

	public UniTask<Boolean> StartMove(IBattleCard attackCard, IBattleCard targetCard) { }

}

