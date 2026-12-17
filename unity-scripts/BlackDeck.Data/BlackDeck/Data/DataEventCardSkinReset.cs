using System.Collections.Generic;

namespace BlackDeck.Data;

public sealed class DataEventCardSkinReset : IDataEventCardSkinReset, IDataEventBase, IEventBase, IHasSourceData
{
	public IDataModelCard Card { get; }

	public string SkinId { get; }

	public SourceData Source { get; }

	public int Level { get; }

	public bool IsSelected { get; }

	public IReadOnlyDictionary<ConfigEnums.ResourceType, int> AddResources { get; }

	public IReadOnlyDictionary<ConfigEnums.ResourceType, int>? RemoveResources { get; }

	public DataEventCardSkinReset(IDataModelCard oldCard, string skinId, SourceData source, int level, IReadOnlyDictionary<ConfigEnums.ResourceType, int> addResources, IReadOnlyDictionary<ConfigEnums.ResourceType, int> removeResources, bool isSelected)
	{
	}

	public DataEventCardSkinReset(IDataModelCard oldCard, string skinId, SourceData source, int level, IReadOnlyDictionary<ConfigEnums.ResourceType, int> addResources, bool isSelected)
	{
	}
}
