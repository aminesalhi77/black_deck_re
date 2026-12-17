namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class ListVirtualMachineSummariesResponse : PlayFabResultCommon
{
	public int PageSize; //Field offset: 0x20
	public string SkipToken; //Field offset: 0x28
	public List<VirtualMachineSummary> VirtualMachines; //Field offset: 0x30

	public ListVirtualMachineSummariesResponse() { }

}

