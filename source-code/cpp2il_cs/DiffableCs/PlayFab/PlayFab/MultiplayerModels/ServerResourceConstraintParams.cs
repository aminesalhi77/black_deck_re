namespace PlayFab.MultiplayerModels;

public class ServerResourceConstraintParams : PlayFabBaseModel
{
	public double CpuLimit; //Field offset: 0x10
	public double MemoryLimitGB; //Field offset: 0x18

	public ServerResourceConstraintParams() { }

}

