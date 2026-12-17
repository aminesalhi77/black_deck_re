namespace PlayFab.DataModels;

[Nullable(0)]
[NullableContext(1)]
public class InitiateFileUploadMetadata : PlayFabBaseModel
{
	public string FileName; //Field offset: 0x10
	public string UploadUrl; //Field offset: 0x18

	public InitiateFileUploadMetadata() { }

}

