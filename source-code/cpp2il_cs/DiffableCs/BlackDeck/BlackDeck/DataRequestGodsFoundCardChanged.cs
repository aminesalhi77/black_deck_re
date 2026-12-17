namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestGodsFoundCardChanged : BaseRequest<DataRequestGodsFoundCardChanged, DataResultGodsFoundCardChanged>
{
	public IEnumerable<String> CardsName; //Field offset: 0x48

	[JsonConstructor]
	public DataRequestGodsFoundCardChanged() { }

	public DataRequestGodsFoundCardChanged(IEnumerable<String> cardsName) { }

}

