namespace PlayFab.MultiplayerModels;

public class Statistics : PlayFabBaseModel
{
	public double Average; //Field offset: 0x10
	public double Percentile50; //Field offset: 0x18
	public double Percentile90; //Field offset: 0x20
	public double Percentile99; //Field offset: 0x28

	public Statistics() { }

}

