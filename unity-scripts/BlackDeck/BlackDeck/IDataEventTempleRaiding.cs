using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IDataEventTempleRaiding : IDataEventBase, IEventBase
{
	public enum EventType
	{
		Init = 0,
		Complete = 1,
		Exit = 2,
		Resume = 3,
		Outcome = 4
	}

	public enum TileContent
	{
		Empty = 0,
		RandomReward = 1,
		Stone = 2
	}

	string Id { get; }

	int Stage { get; }

	EventType Type { get; }

	TileContent Content { get; }

	IConfigTempleRaiding Config { get; }

	IEnumerable<RectInt> Items { get; }

	IReadOnlyList<IDataModelItem> Loot { get; }

	Vector2Int Cell { get; }

	int ClosedTilesCounter { get; }

	int EmptyTilesCounter { get; }

	int StoneTilesCounter { get; }

	int RewardTilesCounter { get; }

	int UnlockedStones { get; }
}
