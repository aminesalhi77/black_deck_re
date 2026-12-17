namespace PlayFab.SharedModels;

[Nullable(0)]
[NullableContext(1)]
public class PlayFabResultCommon : PlayFabBaseModel
{
	public PlayFabRequestCommon Request; //Field offset: 0x10
	public object CustomData; //Field offset: 0x18

	public PlayFabResultCommon() { }

}

