namespace PlayFab.MultiplayerModels;

public class DynamicStandbySettings : PlayFabBaseModel
{
	[Nullable(1)]
	public List<DynamicStandbyThreshold> DynamicFloorMultiplierThresholds; //Field offset: 0x10
	public bool IsEnabled; //Field offset: 0x18
	public Nullable<Int32> RampDownSeconds; //Field offset: 0x1C

	public DynamicStandbySettings() { }

}

