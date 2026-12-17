namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class PlayStation5Payload : PlayFabBaseModel
{
	public List<String> Ids; //Field offset: 0x10
	public string ServiceLabel; //Field offset: 0x18

	public PlayStation5Payload() { }

}

