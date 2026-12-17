namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class InviteToLobbyRequest : PlayFabRequestCommon
{
	public Dictionary<String, String> CustomTags; //Field offset: 0x18
	public EntityKey InviteeEntity; //Field offset: 0x20
	public string LobbyId; //Field offset: 0x28
	public EntityKey MemberEntity; //Field offset: 0x30

	public InviteToLobbyRequest() { }

}

