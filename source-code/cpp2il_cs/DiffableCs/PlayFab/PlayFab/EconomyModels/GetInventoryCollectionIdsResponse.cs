namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class GetInventoryCollectionIdsResponse : PlayFabResultCommon
{
	public List<String> CollectionIds; //Field offset: 0x20
	public string ContinuationToken; //Field offset: 0x28

	public GetInventoryCollectionIdsResponse() { }

}

