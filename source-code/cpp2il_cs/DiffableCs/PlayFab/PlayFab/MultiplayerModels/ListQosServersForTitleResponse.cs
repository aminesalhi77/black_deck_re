namespace PlayFab.MultiplayerModels;

[Nullable(0)]
[NullableContext(1)]
public class ListQosServersForTitleResponse : PlayFabResultCommon
{
	public int PageSize; //Field offset: 0x20
	public List<QosServer> QosServers; //Field offset: 0x28
	public string SkipToken; //Field offset: 0x30

	public ListQosServersForTitleResponse() { }

}

