using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureCardAscension : IFeature
{
	event Action<IDataEventCardAscension> OnCardAscension;

	event Action<ConfigEnums.ResourceType, int> OnMixSouls;

	UniTask CardAscension(IDeckCard targetCard);

	IReadOnlyList<IResourcePrice> GetAscensionPrice(IDeckCard card);

	bool CheckAscensionPrice(IDeckCard card);

	IReadOnlyList<IResourceItem> GetAllAscensionResourceTypes();

	bool TryGetSoulPrevTier(ConfigEnums.ResourceType soul, out ConfigEnums.ResourceType outValue);

	bool TryGetSoulNextTier(ConfigEnums.ResourceType soul, out ConfigEnums.ResourceType outValue);

	int GetSoulMixPrice(ConfigEnums.ResourceType targetSoul, int amount);

	bool CheckSoulMixResources(ConfigEnums.ResourceType targetSoul, int amount);

	UniTask MixSouls(ConfigEnums.ResourceType targetSoul, int amount);
}
