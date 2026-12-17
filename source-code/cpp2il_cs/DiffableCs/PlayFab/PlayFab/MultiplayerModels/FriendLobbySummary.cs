namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class FriendLobbySummary : PlayFabBaseModel
{
	public string ConnectionString; //Field offset: 0x10
	public uint CurrentPlayers; //Field offset: 0x18
	public List<EntityKey> Friends; //Field offset: 0x20
	public string LobbyId; //Field offset: 0x28
	public uint MaxPlayers; //Field offset: 0x30
	public Nullable<MembershipLock> MembershipLock; //Field offset: 0x34
	public EntityKey Owner; //Field offset: 0x40
	public Dictionary<String, String> SearchData; //Field offset: 0x48

	public FriendLobbySummary() { }

}

