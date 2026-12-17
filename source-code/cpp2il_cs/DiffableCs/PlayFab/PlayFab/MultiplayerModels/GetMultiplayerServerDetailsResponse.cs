namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class GetMultiplayerServerDetailsResponse : PlayFabResultCommon
{
	public string BuildId; //Field offset: 0x20
	public List<ConnectedPlayer> ConnectedPlayers; //Field offset: 0x28
	public string FQDN; //Field offset: 0x30
	public string IPV4Address; //Field offset: 0x38
	public Nullable<DateTime> LastStateTransitionTime; //Field offset: 0x40
	public List<Port> Ports; //Field offset: 0x50
	public string Region; //Field offset: 0x58
	public string ServerId; //Field offset: 0x60
	public string SessionId; //Field offset: 0x68
	public string State; //Field offset: 0x70
	public string VmId; //Field offset: 0x78

	public GetMultiplayerServerDetailsResponse() { }

}

