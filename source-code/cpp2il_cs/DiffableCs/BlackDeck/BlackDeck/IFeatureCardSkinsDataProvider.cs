namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureCardSkinsDataProvider
{

	public UniTask<Boolean> AltUpgradeCardSkin(IDeckCard deckCard, string skinId, IReadOnlyDictionary<ResourceType, Int32> price, CancellationToken token) { }

	public UniTask AssignCardSkin(IDeckCard deckCard, string skinId, CancellationToken token) { }

	public int GetAvailableSkinsCount(string skinId) { }

	public IReadOnlyList<IDataModelCardSkin> GetCardAttachedSkins(string cardId) { }

	public CardSkinState GetCardSkinState(IDeckCard deckCard, string skinId) { }

	public int GetCurrentSkinLevel(IDeckCard deckCard, string skinId) { }

	public int GetResourceCount(ResourceType resourceType) { }

	public string GetSelectedCardSkinId(IDeckCard deckCard) { }

	public bool HasResource(int price, ResourceType resourceType) { }

	public UniTask ResetCardSkin(IDeckCard deckCard, string skinId, int price, ResourceType priceResource, IReadOnlyDictionary<ResourceType, Int32> returnResources, CancellationToken token) { }

	public UniTask SelectCardSkin(IDeckCard deckCard, string skinId, CancellationToken token) { }

	public UniTask SelectDefaultCardSkin(IDeckCard deckCard, CancellationToken token) { }

	public UniTask<Boolean> UpgradeCardSkin(IDeckCard deckCard, string skinId, int price, ResourceType resourceType, CancellationToken token) { }

}

