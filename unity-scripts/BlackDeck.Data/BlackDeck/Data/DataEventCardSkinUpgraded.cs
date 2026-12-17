using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataEventCardSkinUpgraded : IDataEventCardSkinUpgraded, IDataEventBase, IEventBase
{
	public string SkinId { get; }

	public string Source { get; }

	public string CardId { get; }

	public IReadOnlyDictionary<ConfigEnums.ResourceType, int> Price { get; }

	public DataEventCardSkinUpgraded(string skinId, string source, string cardId, IReadOnlyDictionary<ConfigEnums.ResourceType, int> price)
	{
	}
}
