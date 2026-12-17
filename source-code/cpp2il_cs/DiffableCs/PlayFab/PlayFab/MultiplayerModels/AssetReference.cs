namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class AssetReference : PlayFabBaseModel
{
	public string FileName; //Field offset: 0x10
	public string MountPath; //Field offset: 0x18

	public AssetReference() { }

}

