namespace PlayFab.MultiplayerModels;

public class Port : PlayFabBaseModel
{
	[Nullable(1)]
	public string Name; //Field offset: 0x10
	public int Num; //Field offset: 0x18
	public ProtocolType Protocol; //Field offset: 0x1C

	public Port() { }

}

