namespace PlayFab.ClientModels;

public class GetAdPlacementsResult : PlayFabResultCommon
{
	[Nullable(1)]
	public List<AdPlacementDetails> AdPlacements; //Field offset: 0x20

	public GetAdPlacementsResult() { }

}

