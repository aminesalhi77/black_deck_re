namespace PlayFab.EconomyModels;

public class UploadInfo : PlayFabBaseModel
{
	[Nullable(1)]
	public string FileName; //Field offset: 0x10

	public UploadInfo() { }

}

