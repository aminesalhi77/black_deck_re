namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class BuildRegion : PlayFabBaseModel
{
	public CurrentServerStats CurrentServerStats; //Field offset: 0x10
	public DynamicStandbySettings DynamicStandbySettings; //Field offset: 0x18
	public bool IsAssetReplicationComplete; //Field offset: 0x20
	public int MaxServers; //Field offset: 0x24
	public Nullable<Int32> MultiplayerServerCountPerVm; //Field offset: 0x28
	public string Region; //Field offset: 0x30
	public ScheduledStandbySettings ScheduledStandbySettings; //Field offset: 0x38
	public int StandbyServers; //Field offset: 0x40
	public string Status; //Field offset: 0x48
	public Nullable<AzureVmSize> VmSize; //Field offset: 0x50

	public BuildRegion() { }

}

