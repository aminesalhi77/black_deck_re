using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IBattleLogicsDelivery
{
	void Reset();

	UniTask DeliveryEffectStart(List<IBattleCardEffect> effects);

	void DeliveryChainDamageEffect(List<IBattleCardEffect> cardEffects, IBattleCard fxStartPosCard = null);

	UniTask<bool> StartMove(IBattleCard attackCard, IBattleCard targetCard);

	void AddEffect(IBattleCard targetCard, IBattleCard ownerCard, List<IBattleCardEffect> effects, bool isRetaliate = false);
}
