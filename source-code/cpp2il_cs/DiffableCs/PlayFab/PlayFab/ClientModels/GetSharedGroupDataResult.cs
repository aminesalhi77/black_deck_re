namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetSharedGroupDataResult : PlayFabResultCommon
{
	public Dictionary<String, SharedGroupDataRecord> Data; //Field offset: 0x20
	public List<String> Members; //Field offset: 0x28

	public GetSharedGroupDataResult() { }

}

