using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestTutorialReceiveResources : BaseRequest<DataRequestTutorialReceiveResources, DataResultTutorialReceiveResources>
{
	public List<ResourceCount> Resources;

	[JsonConstructor]
	public DataRequestTutorialReceiveResources()
	{
	}

	public DataRequestTutorialReceiveResources(List<ResourceCount> resources)
	{
	}
}
