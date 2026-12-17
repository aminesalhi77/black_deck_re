using System.Collections.Generic;

namespace BlackDeck;

public sealed class DataRequestArenaInfo : BaseRequest<DataRequestArenaInfo, DataResultArenaInfo>
{
	public IReadOnlyList<string> Ids;

	public NetworkResultArenaInfo Response;

	public bool UpdateUI;
}
