using Newtonsoft.Json;
using UnityEngine;

namespace BlackDeck.Data;

public class DataRequestTempleRaidingReshuffle : BaseRequest<DataRequestTempleRaidingReshuffle, DataResultTempleRaidingReshuffle>
{
	public Vector2Int[] Items;

	public Vector2Int FieldSize;

	[JsonConstructor]
	public DataRequestTempleRaidingReshuffle()
	{
	}

	public DataRequestTempleRaidingReshuffle(Vector2Int fieldSize, Vector2Int[] items)
	{
	}
}
