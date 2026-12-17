namespace PlayFab.MultiplayerModels;

public class MatchmakingQueueTeam : PlayFabBaseModel
{
	public uint MaxTeamSize; //Field offset: 0x10
	public uint MinTeamSize; //Field offset: 0x14
	[Nullable(1)]
	public string Name; //Field offset: 0x18

	public MatchmakingQueueTeam() { }

}

