namespace PlayFab.MultiplayerModels;

public class DynamicStandbyThreshold : PlayFabBaseModel
{
	public double Multiplier; //Field offset: 0x10
	public double TriggerThresholdPercentage; //Field offset: 0x18

	public DynamicStandbyThreshold() { }

}

