using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataRequestResetCardSkin : BaseRequest<DataRequestResetCardSkin, DataRequestResetCardSkinResult>
{
	public string CardId { get; }

	public string SkinId { get; }

	public int Price { get; }

	public ConfigEnums.ResourceType PriceResource { get; }

	public IReadOnlyDictionary<ConfigEnums.ResourceType, int> ReturnResources { get; }

	public DataRequestResetCardSkin(string cardId, string skinId, int price, ConfigEnums.ResourceType priceResource, IReadOnlyDictionary<ConfigEnums.ResourceType, int> returnResources)
	{
	}
}
