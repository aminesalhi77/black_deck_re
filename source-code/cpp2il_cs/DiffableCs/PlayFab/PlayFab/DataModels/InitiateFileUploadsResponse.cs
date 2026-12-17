namespace PlayFab.DataModels;

[Nullable(0)]
[NullableContext(1)]
public class InitiateFileUploadsResponse : PlayFabResultCommon
{
	public EntityKey Entity; //Field offset: 0x20
	public int ProfileVersion; //Field offset: 0x28
	public List<InitiateFileUploadMetadata> UploadDetails; //Field offset: 0x30

	public InitiateFileUploadsResponse() { }

}

