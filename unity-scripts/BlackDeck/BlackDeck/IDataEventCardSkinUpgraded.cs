using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventCardSkinUpgraded : IDataEventBase, IEventBase
{
	string SkinId { get; }

	string Source { get; }

	string CardId { get; }

	IReadOnlyDictionary<ConfigEnums.ResourceType, int> Price { get; }
}
