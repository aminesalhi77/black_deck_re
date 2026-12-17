namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class VirtualMachineSummary : PlayFabBaseModel
{
	public string HealthStatus; //Field offset: 0x10
	public string State; //Field offset: 0x18
	public string VmId; //Field offset: 0x20

	public VirtualMachineSummary() { }

}

