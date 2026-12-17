namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class MatchmakeResult : PlayFabResultCommon
{
	public string Expires; //Field offset: 0x20
	public string LobbyID; //Field offset: 0x28
	public Nullable<Int32> PollWaitTimeMS; //Field offset: 0x30
	public string ServerIPV4Address; //Field offset: 0x38
	public string ServerIPV6Address; //Field offset: 0x40
	public Nullable<Int32> ServerPort; //Field offset: 0x48
	public string ServerPublicDNSName; //Field offset: 0x50
	public Nullable<MatchmakeStatus> Status; //Field offset: 0x58
	public string Ticket; //Field offset: 0x60

	public MatchmakeResult() { }

}

