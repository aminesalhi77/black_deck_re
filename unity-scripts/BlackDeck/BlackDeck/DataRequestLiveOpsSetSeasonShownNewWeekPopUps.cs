using System.Collections.Generic;

namespace BlackDeck;

public class DataRequestLiveOpsSetSeasonShownNewWeekPopUps : BaseRequest<DataRequestLiveOpsSetSeasonShownNewWeekPopUps, DataResultLiveOpsSetSeasonShownNewWeekPopUps>
{
	public Dictionary<string, int> SeasonShownNewWeekPopUps;

	public DataRequestLiveOpsSetSeasonShownNewWeekPopUps(Dictionary<string, int> seasonShownNewWeekPopUps)
	{
	}
}
