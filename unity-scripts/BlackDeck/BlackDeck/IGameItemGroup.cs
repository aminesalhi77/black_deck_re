using System.Collections.Generic;

namespace BlackDeck;

public interface IGameItemGroup
{
	string GroupID { get; }

	ConfigEnums.LootGroupType GroupType { get; }

	bool IsFragmentSummonGroup { get; }

	IReadOnlyList<IGameItemWeight> Items { get; }

	IEnumerable<IDataLootConfig> GetLootItems(IGameRandom random, int groupRandValue = -1);

	bool IsContainsCardSkin(string cardSkinId);
}
