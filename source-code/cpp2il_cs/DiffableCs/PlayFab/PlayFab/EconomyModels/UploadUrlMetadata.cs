namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class UploadUrlMetadata : PlayFabBaseModel
{
	public string FileName; //Field offset: 0x10
	public string Id; //Field offset: 0x18
	public string Url; //Field offset: 0x20

	public UploadUrlMetadata() { }

}

