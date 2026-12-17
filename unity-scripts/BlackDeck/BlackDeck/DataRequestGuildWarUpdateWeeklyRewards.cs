using Newtonsoft.Json;

namespace BlackDeck;

public sealed class DataRequestGuildWarUpdateWeeklyRewards : BaseRequest<DataRequestGuildWarUpdateWeeklyRewards, DataResultGuildWarUpdateWeeklyRewards>
{
	public bool IsAddPrevious;

	public bool IsAddCurrent;

	public int PreviousWeek;

	public int CurrentWeek;

	public int PreviousIsoYear;

	public int CurrentIsoYear;

	[JsonConstructor]
	public DataRequestGuildWarUpdateWeeklyRewards()
	{
	}

	public DataRequestGuildWarUpdateWeeklyRewards(int previousWeek, int currentWeek, bool isAddPrevious, bool isAddCurrent, int previousIsoYear, int currentIsoYear)
	{
	}
}
