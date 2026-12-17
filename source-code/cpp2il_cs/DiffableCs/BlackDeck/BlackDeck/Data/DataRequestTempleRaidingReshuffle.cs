namespace BlackDeck.Data;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestTempleRaidingReshuffle : BaseRequest<DataRequestTempleRaidingReshuffle, DataResultTempleRaidingReshuffle>
{
	public Vector2Int[] Items; //Field offset: 0x48
	public Vector2Int FieldSize; //Field offset: 0x50

	[JsonConstructor]
	public DataRequestTempleRaidingReshuffle() { }

	public DataRequestTempleRaidingReshuffle(Vector2Int fieldSize, Vector2Int[] items) { }

}

