using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Data;

public sealed class DataRequestTempleRaidingInitState : BaseRequest<DataRequestTempleRaidingInitState, DataResultTempleRaidingInitState>
{
	public string LiveOpsId;

	public int Level;

	public Vector2Int[] Items;

	public string? LootPackage;

	public IEnumerable<RectInt>? PreviousItemsField;

	[JsonConstructor]
	public DataRequestTempleRaidingInitState()
	{
	}

	public DataRequestTempleRaidingInitState(string liveOpsId, int level, Vector2Int[] items, string? lootPackage, IEnumerable<RectInt>? previousItemsField)
	{
	}
}
