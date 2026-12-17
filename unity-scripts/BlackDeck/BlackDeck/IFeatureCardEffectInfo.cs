using System.Collections.Generic;

namespace BlackDeck;

public interface IFeatureCardEffectInfo : IFeature
{
	bool IsCardEffectDebug { get; }

	IReadOnlyList<IBattleCardEffectUIData> GetBattleCardEffects(IBattleCard battleCard);
}
