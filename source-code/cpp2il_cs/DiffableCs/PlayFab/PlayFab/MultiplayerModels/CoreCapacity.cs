namespace PlayFab.MultiplayerModels;

public class CoreCapacity : PlayFabBaseModel
{
	public int Available; //Field offset: 0x10
	[Nullable(1)]
	public string Region; //Field offset: 0x18
	public int Total; //Field offset: 0x20
	public Nullable<AzureVmFamily> VmFamily; //Field offset: 0x24

	public CoreCapacity() { }

}

