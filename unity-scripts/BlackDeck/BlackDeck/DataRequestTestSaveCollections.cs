using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataRequestTestSaveCollections : BaseRequest<DataRequestTestSaveCollections, DataResultTestSaveCollections>
{
	public List<(IDataRequest request, Dictionary<string, string> collectionsJson)> Requests;
}
