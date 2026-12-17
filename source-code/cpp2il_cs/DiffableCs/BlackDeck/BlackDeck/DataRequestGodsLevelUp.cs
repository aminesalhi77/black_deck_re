namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class DataRequestGodsLevelUp : BaseRequest<DataRequestGodsLevelUp, DataResultGodsLevelUp>
{
	public string CardId; //Field offset: 0x48

	[JsonConstructor]
	public DataRequestGodsLevelUp() { }

	public DataRequestGodsLevelUp(string cardId) { }

}

