namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class KongregatePlayFabIdPair : PlayFabBaseModel
{
	public string KongregateId; //Field offset: 0x10
	public string PlayFabId; //Field offset: 0x18

	public KongregatePlayFabIdPair() { }

}

