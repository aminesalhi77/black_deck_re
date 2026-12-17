namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class LobbySummary : PlayFabBaseModel
{
	public string ConnectionString; //Field offset: 0x10
	public uint CurrentPlayers; //Field offset: 0x18
	public string LobbyId; //Field offset: 0x20
	public uint MaxPlayers; //Field offset: 0x28
	public Nullable<MembershipLock> MembershipLock; //Field offset: 0x2C
	public EntityKey Owner; //Field offset: 0x38
	public Dictionary<String, String> SearchData; //Field offset: 0x40

	public LobbySummary() { }

}

