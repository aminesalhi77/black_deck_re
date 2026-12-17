namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class Certificate : PlayFabBaseModel
{
	public string Base64EncodedValue; //Field offset: 0x10
	public string Name; //Field offset: 0x18
	public string Password; //Field offset: 0x20

	public Certificate() { }

}

