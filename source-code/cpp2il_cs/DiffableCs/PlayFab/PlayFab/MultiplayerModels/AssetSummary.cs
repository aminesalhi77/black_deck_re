namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class AssetSummary : PlayFabBaseModel
{
	public string FileName; //Field offset: 0x10
	public Dictionary<String, String> Metadata; //Field offset: 0x18

	public AssetSummary() { }

}

