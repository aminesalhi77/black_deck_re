namespace PlayFab.DataModels;

[Nullable(0)]
[NullableContext(1)]
public class FinalizeFileUploadsResponse : PlayFabResultCommon
{
	public EntityKey Entity; //Field offset: 0x20
	public Dictionary<String, GetFileMetadata> Metadata; //Field offset: 0x28
	public int ProfileVersion; //Field offset: 0x30

	public FinalizeFileUploadsResponse() { }

}

