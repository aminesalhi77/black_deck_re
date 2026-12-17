namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class Lobby : PlayFabBaseModel
{
	public AccessPolicy AccessPolicy; //Field offset: 0x10
	public uint ChangeNumber; //Field offset: 0x14
	public string ConnectionString; //Field offset: 0x18
	public Dictionary<String, String> LobbyData; //Field offset: 0x20
	public string LobbyId; //Field offset: 0x28
	public uint MaxPlayers; //Field offset: 0x30
	public List<Member> Members; //Field offset: 0x38
	public MembershipLock MembershipLock; //Field offset: 0x40
	public EntityKey Owner; //Field offset: 0x48
	public Nullable<OwnerMigrationPolicy> OwnerMigrationPolicy; //Field offset: 0x50
	public string PubSubConnectionHandle; //Field offset: 0x58
	public Dictionary<String, String> SearchData; //Field offset: 0x60
	public bool UseConnections; //Field offset: 0x68

	public Lobby() { }

}

