using System.Collections.Generic;

namespace BlackDeck;

public interface IDataEventCardSkinReset : IDataEventBase, IEventBase, IHasSourceData
{
	IDataModelCard Card { get; }

	string SkinId { get; }

	int Level { get; }

	bool IsSelected { get; }

	IReadOnlyDictionary<ConfigEnums.ResourceType, int> AddResources { get; }

	IReadOnlyDictionary<ConfigEnums.ResourceType, int>? RemoveResources { get; }
}
