using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public sealed class DataEventTempleRaiding : IDataEventTempleRaiding, IDataEventBase, IEventBase
{
	public string Id { get; }

	public int Stage { get; }

	public IDataEventTempleRaiding.EventType Type { get; }

	public IDataEventTempleRaiding.TileContent Content { get; }

	public IConfigTempleRaiding Config { get; }

	public IEnumerable<RectInt> Items { get; }

	public Vector2Int Cell { get; }

	public IReadOnlyList<IDataModelItem>? Loot { get; }

	public int ClosedTilesCounter { get; }

	public int EmptyTilesCounter { get; }

	public int StoneTilesCounter { get; }

	public int RewardTilesCounter { get; }

	public int UnlockedStones { get; }

	public DataEventTempleRaiding(string eventId, int stage, IDataEventTempleRaiding.EventType type, IConfigTempleRaiding config, IEnumerable<RectInt> items)
	{
	}

	public DataEventTempleRaiding(string eventId, int stage, IDataEventTempleRaiding.EventType type, IConfigTempleRaiding config, IEnumerable<RectInt> items, IDataModelTempleRaiding dataModel, int unlockedStones)
	{
	}

	public DataEventTempleRaiding(string eventId, int stage, IDataEventTempleRaiding.EventType type, IConfigTempleRaiding config, IEnumerable<RectInt> items, IDataModelTempleRaiding dataModel, int unlockedStones, IReadOnlyList<IDataModelItem>? randomLoot = null)
	{
	}

	public DataEventTempleRaiding(string eventId, int stage, IDataEventTempleRaiding.EventType type, IConfigTempleRaiding config, IEnumerable<RectInt> items, IDataModelTempleRaiding dataModel, int unlockedStones, IDataEventTempleRaiding.TileContent tileContent, Vector2Int cell, IReadOnlyList<IDataModelItem>? randomLoot = null)
	{
	}
}
