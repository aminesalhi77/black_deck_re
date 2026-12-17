namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class CreateLobbyRequest : PlayFabRequestCommon
{
	public Nullable<AccessPolicy> AccessPolicy; //Field offset: 0x18
	public Dictionary<String, String> CustomTags; //Field offset: 0x20
	public Dictionary<String, String> LobbyData; //Field offset: 0x28
	public uint MaxPlayers; //Field offset: 0x30
	public List<Member> Members; //Field offset: 0x38
	public EntityKey Owner; //Field offset: 0x40
	public Nullable<OwnerMigrationPolicy> OwnerMigrationPolicy; //Field offset: 0x48
	public Dictionary<String, String> SearchData; //Field offset: 0x50
	public bool UseConnections; //Field offset: 0x58

	public CreateLobbyRequest() { }

}

