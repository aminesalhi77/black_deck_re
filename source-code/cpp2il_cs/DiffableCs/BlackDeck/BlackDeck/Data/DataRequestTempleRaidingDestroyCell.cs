namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestTempleRaidingDestroyCell : BaseRequest<DataRequestTempleRaidingDestroyCell, DataResultTempleRaidingDestroyCell>
{
	public string EventId; //Field offset: 0x48
	public int Stage; //Field offset: 0x50
	public Vector2Int Position; //Field offset: 0x54
	public bool IsGenerateRandomLoot; //Field offset: 0x5C
	public bool IsContainItem; //Field offset: 0x5D
	public IEnumerable<RectInt> Items; //Field offset: 0x60
	public int UnlockedStones; //Field offset: 0x68

	[JsonConstructor]
	public DataRequestTempleRaidingDestroyCell() { }

	public DataRequestTempleRaidingDestroyCell(string eventId, int stage, Vector2Int position, bool isContainItem, IEnumerable<RectInt> items, int unlockedStones) { }

}

