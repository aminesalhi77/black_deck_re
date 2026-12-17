namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestTempleRaidingInitState : BaseRequest<DataRequestTempleRaidingInitState, DataResultTempleRaidingInitState>
{
	public string LiveOpsId; //Field offset: 0x48
	public int Level; //Field offset: 0x50
	public Vector2Int[] Items; //Field offset: 0x58
	[Nullable(2)]
	public string LootPackage; //Field offset: 0x60
	[Nullable(2)]
	public IEnumerable<RectInt> PreviousItemsField; //Field offset: 0x68

	[JsonConstructor]
	public DataRequestTempleRaidingInitState() { }

	public DataRequestTempleRaidingInitState(string liveOpsId, int level, Vector2Int[] items, string lootPackage, IEnumerable<RectInt> previousItemsField) { }

}

