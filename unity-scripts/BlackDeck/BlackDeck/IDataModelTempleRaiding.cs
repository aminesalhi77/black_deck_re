using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelTempleRaiding
{
	string Id { get; }

	int Level { get; }

	IReadOnlyCollection<bool> Field { get; }

	IReadOnlyList<IDataModelTempleRaidingItem> Items { get; }

	int ClosedTilesCounter { get; }

	int EmptyTilesCounter { get; }

	int StoneTilesCounter { get; }

	int RewardTilesCounter { get; }
}
