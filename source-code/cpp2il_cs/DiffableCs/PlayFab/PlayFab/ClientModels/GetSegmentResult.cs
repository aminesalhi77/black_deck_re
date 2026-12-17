namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GetSegmentResult : PlayFabBaseModel
{
	public string ABTestParent; //Field offset: 0x10
	public string Id; //Field offset: 0x18
	public string Name; //Field offset: 0x20

	public GetSegmentResult() { }

}

