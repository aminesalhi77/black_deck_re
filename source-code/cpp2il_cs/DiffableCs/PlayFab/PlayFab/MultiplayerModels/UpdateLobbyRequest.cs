namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class UpdateLobbyRequest : PlayFabRequestCommon
{
	public Nullable<AccessPolicy> AccessPolicy; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public Dictionary<String, String> LobbyData; //Field offset: 0x28
	public List<String> LobbyDataToDelete; //Field offset: 0x30
	public string LobbyId; //Field offset: 0x38
	public Nullable<UInt32> MaxPlayers; //Field offset: 0x40
	public Dictionary<String, String> MemberData; //Field offset: 0x48
	public List<String> MemberDataToDelete; //Field offset: 0x50
	public EntityKey MemberEntity; //Field offset: 0x58
	public Nullable<MembershipLock> MembershipLock; //Field offset: 0x60
	public EntityKey Owner; //Field offset: 0x68
	public Dictionary<String, String> SearchData; //Field offset: 0x70
	public List<String> SearchDataToDelete; //Field offset: 0x78

	public UpdateLobbyRequest() { }

}

