namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class ContainerImageReference : PlayFabBaseModel
{
	public string ImageName; //Field offset: 0x10
	public string Tag; //Field offset: 0x18

	public ContainerImageReference() { }

}

