namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class DataRequestTutorialReceiveResources : BaseRequest<DataRequestTutorialReceiveResources, DataResultTutorialReceiveResources>
{
	public List<ResourceCount> Resources; //Field offset: 0x48

	[JsonConstructor]
	public DataRequestTutorialReceiveResources() { }

	public DataRequestTutorialReceiveResources(List<ResourceCount> resources) { }

}

