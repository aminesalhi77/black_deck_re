using UnityEngine;

namespace BlackDeck;

public interface ILootPackage
{
	string Id { get; }

	string Name { get; }

	string Description { get; }

	string Icon { get; }

	string AdditionalIcon { get; }

	int SortPriority { get; }

	Color Color { get; }

	ConfigEnums.LootGroupType GroupMode { get; }

	IGameItemGroup GameItemGroup { get; }
}
