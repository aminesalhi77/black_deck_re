namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestUpdateDecks : BaseRequest<DataRequestUpdateDecks, DataResultUpdateDecks>
{
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	public IReadOnlyList<ValueTuple`2<IDataModelDeck, String>> DecksSetId; //Field offset: 0x48
	public IReadOnlyList<NetworkPlayerDeck> SetFrozenDecks; //Field offset: 0x50
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	public IReadOnlyList<ValueTuple`2<NetworkPlayerDeck, String>> SetDecks; //Field offset: 0x58
	public bool IsClearFrozenDecks; //Field offset: 0x60

	public DataRequestUpdateDecks() { }

}

