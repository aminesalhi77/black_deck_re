using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureCardSkinsDataProvider
{
	ConfigEnums.CardSkinState GetCardSkinState(IDeckCard deckCard, string skinId);

	string GetSelectedCardSkinId(IDeckCard deckCard);

	int GetAvailableSkinsCount(string skinId);

	int GetCurrentSkinLevel(IDeckCard deckCard, string skinId);

	IReadOnlyList<IDataModelCardSkin> GetCardAttachedSkins(string cardId);

	bool HasResource(int price, ConfigEnums.ResourceType resourceType);

	int GetResourceCount(ConfigEnums.ResourceType resourceType);

	UniTask AssignCardSkin(IDeckCard deckCard, string skinId, CancellationToken token);

	UniTask SelectCardSkin(IDeckCard deckCard, string skinId, CancellationToken token);

	UniTask SelectDefaultCardSkin(IDeckCard deckCard, CancellationToken token);

	UniTask<bool> UpgradeCardSkin(IDeckCard deckCard, string skinId, int price, ConfigEnums.ResourceType resourceType, CancellationToken token);

	UniTask<bool> AltUpgradeCardSkin(IDeckCard deckCard, string skinId, IReadOnlyDictionary<ConfigEnums.ResourceType, int> price, CancellationToken token);

	UniTask ResetCardSkin(IDeckCard deckCard, string skinId, int price, ConfigEnums.ResourceType priceResource, IReadOnlyDictionary<ConfigEnums.ResourceType, int> returnResources, CancellationToken token);
}
