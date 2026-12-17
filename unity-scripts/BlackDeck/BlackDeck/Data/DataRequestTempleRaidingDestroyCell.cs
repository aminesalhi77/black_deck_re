using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Data;

public sealed class DataRequestTempleRaidingDestroyCell : BaseRequest<DataRequestTempleRaidingDestroyCell, DataResultTempleRaidingDestroyCell>
{
	public string EventId;

	public int Stage;

	public Vector2Int Position;

	public bool IsGenerateRandomLoot;

	public bool IsContainItem;

	public IEnumerable<RectInt> Items;

	public int UnlockedStones;

	[JsonConstructor]
	public DataRequestTempleRaidingDestroyCell()
	{
	}

	public DataRequestTempleRaidingDestroyCell(string eventId, int stage, Vector2Int position, bool isContainItem, IEnumerable<RectInt> items, int unlockedStones)
	{
	}
}
