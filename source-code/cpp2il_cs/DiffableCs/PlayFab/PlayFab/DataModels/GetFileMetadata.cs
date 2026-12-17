namespace PlayFab.DataModels;

[Nullable(0)]
[NullableContext(1)]
public class GetFileMetadata : PlayFabBaseModel
{
	public string Checksum; //Field offset: 0x10
	public string DownloadUrl; //Field offset: 0x18
	public string FileName; //Field offset: 0x20
	public DateTime LastModified; //Field offset: 0x28
	public int Size; //Field offset: 0x30

	public GetFileMetadata() { }

}

