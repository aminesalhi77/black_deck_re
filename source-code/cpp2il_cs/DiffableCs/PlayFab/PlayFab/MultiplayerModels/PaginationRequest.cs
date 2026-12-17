namespace PlayFab.MultiplayerModels;

public class PaginationRequest : PlayFabBaseModel
{
	[Nullable(1)]
	public string ContinuationToken; //Field offset: 0x10
	public Nullable<UInt32> PageSizeRequested; //Field offset: 0x18

	public PaginationRequest() { }

}

