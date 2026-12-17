using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildWarChanged : BaseRequest<DataRequestGuildWarChanged, DataResultGuildWarChanged>
{
	public string CurrentWarId;

	public long WarEnergyRefreshTimeTicks;

	[JsonConstructor]
	public DataRequestGuildWarChanged()
	{
	}

	public DataRequestGuildWarChanged(string currentWarId, long warEnergyRefreshTimeTicks)
	{
	}
}
