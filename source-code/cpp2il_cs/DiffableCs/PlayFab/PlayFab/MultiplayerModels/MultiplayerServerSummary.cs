namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class MultiplayerServerSummary : PlayFabBaseModel
{
	public List<ConnectedPlayer> ConnectedPlayers; //Field offset: 0x10
	public Nullable<DateTime> LastStateTransitionTime; //Field offset: 0x18
	public string Region; //Field offset: 0x28
	public string ServerId; //Field offset: 0x30
	public string SessionId; //Field offset: 0x38
	public string State; //Field offset: 0x40
	public string VmId; //Field offset: 0x48

	public MultiplayerServerSummary() { }

}

