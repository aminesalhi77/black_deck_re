namespace PlayFab.DataModels;

[Nullable(0)]
[NullableContext(1)]
public class SetObjectsRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey Entity; //Field offset: 0x20
	public Nullable<Int32> ExpectedProfileVersion; //Field offset: 0x28
	public List<SetObject> Objects; //Field offset: 0x30

	public SetObjectsRequest() { }

}

