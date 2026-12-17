using System.Collections.Generic;

namespace BlackDeck;

public class DataRequestUpdateDecks : BaseRequest<DataRequestUpdateDecks, DataResultUpdateDecks>
{
	public IReadOnlyList<(IDataModelDeck, string)> DecksSetId;

	public IReadOnlyList<NetworkPlayerDeck> SetFrozenDecks;

	public IReadOnlyList<(NetworkPlayerDeck, string)> SetDecks;

	public bool IsClearFrozenDecks;
}
