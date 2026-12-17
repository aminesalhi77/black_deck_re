namespace PlayFab.MultiplayerModels;

public class TeamTicketSizeSimilarityRule : PlayFabBaseModel
{
	[Nullable(1)]
	public string Name; //Field offset: 0x10
	public Nullable<UInt32> SecondsUntilOptional; //Field offset: 0x18

	public TeamTicketSizeSimilarityRule() { }

}

