namespace PlayFab.MultiplayerModels;

public class CurrentServerStats : PlayFabBaseModel
{
	public int Active; //Field offset: 0x10
	public int Propping; //Field offset: 0x14
	public int StandingBy; //Field offset: 0x18
	public int Total; //Field offset: 0x1C

	public CurrentServerStats() { }

}

