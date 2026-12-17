namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class DataRequestTestSaveCollections : BaseRequest<DataRequestTestSaveCollections, DataResultTestSaveCollections>
{
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"request", "collectionsJson"})]
	public List<ValueTuple`2<IDataRequest, Dictionary`2<String, String>>> Requests; //Field offset: 0x48

	public DataRequestTestSaveCollections() { }

}

