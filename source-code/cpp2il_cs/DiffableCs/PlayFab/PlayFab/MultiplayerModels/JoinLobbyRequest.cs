namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class JoinLobbyRequest : PlayFabRequestCommon
{
	public string ConnectionString; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public Dictionary<String, String> MemberData; //Field offset: 0x28
	public EntityKey MemberEntity; //Field offset: 0x30

	public JoinLobbyRequest() { }

}

