namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class BuildRegionParams : PlayFabBaseModel
{
	public DynamicStandbySettings DynamicStandbySettings; //Field offset: 0x10
	public int MaxServers; //Field offset: 0x18
	public Nullable<Int32> MultiplayerServerCountPerVm; //Field offset: 0x1C
	public string Region; //Field offset: 0x28
	public ScheduledStandbySettings ScheduledStandbySettings; //Field offset: 0x30
	public int StandbyServers; //Field offset: 0x38
	public Nullable<AzureVmSize> VmSize; //Field offset: 0x3C

	public BuildRegionParams() { }

}

