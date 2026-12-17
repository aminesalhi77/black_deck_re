namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class MatchmakingPlayerWithTeamAssignment : PlayFabBaseModel
{
	public MatchmakingPlayerAttributes Attributes; //Field offset: 0x10
	public EntityKey Entity; //Field offset: 0x18
	public string TeamId; //Field offset: 0x20

	public MatchmakingPlayerWithTeamAssignment() { }

}

