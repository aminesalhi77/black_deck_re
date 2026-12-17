using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGodsFoundCardChanged : BaseRequest<DataRequestGodsFoundCardChanged, DataResultGodsFoundCardChanged>
{
	public IEnumerable<string> CardsName;

	[JsonConstructor]
	public DataRequestGodsFoundCardChanged()
	{
	}

	public DataRequestGodsFoundCardChanged(IEnumerable<string> cardsName)
	{
	}
}
