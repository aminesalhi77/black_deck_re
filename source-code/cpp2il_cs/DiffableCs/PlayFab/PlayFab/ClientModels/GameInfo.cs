namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class GameInfo : PlayFabBaseModel
{
	public string BuildVersion; //Field offset: 0x10
	public string GameMode; //Field offset: 0x18
	public string GameServerData; //Field offset: 0x20
	public Nullable<GameInstanceState> GameServerStateEnum; //Field offset: 0x28
	public Nullable<DateTime> LastHeartbeat; //Field offset: 0x30
	public string LobbyID; //Field offset: 0x40
	public Nullable<Int32> MaxPlayers; //Field offset: 0x48
	public List<String> PlayerUserIds; //Field offset: 0x50
	public Nullable<Region> Region; //Field offset: 0x58
	public uint RunTime; //Field offset: 0x60
	public string ServerIPV4Address; //Field offset: 0x68
	public string ServerIPV6Address; //Field offset: 0x70
	public Nullable<Int32> ServerPort; //Field offset: 0x78
	public string ServerPublicDNSName; //Field offset: 0x80
	public string StatisticName; //Field offset: 0x88
	public Dictionary<String, String> Tags; //Field offset: 0x90

	public GameInfo() { }

}

