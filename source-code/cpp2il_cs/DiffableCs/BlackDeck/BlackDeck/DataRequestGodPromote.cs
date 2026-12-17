namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestGodPromote : BaseRequest<DataRequestGodPromote, DataRequestResultGodPromote>
{
	public string CardId; //Field offset: 0x48

	[JsonConstructor]
	public DataRequestGodPromote() { }

	public DataRequestGodPromote(string cardId) { }

}

