namespace PlayFab.MultiplayerModels;

public class PaginationResponse : PlayFabBaseModel
{
	[Nullable(1)]
	public string ContinuationToken; //Field offset: 0x10
	public Nullable<UInt32> TotalMatchedLobbyCount; //Field offset: 0x18

	public PaginationResponse() { }

}

