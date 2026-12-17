namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class DataRequestGuildWarUpdateWeeklyRewards : BaseRequest<DataRequestGuildWarUpdateWeeklyRewards, DataResultGuildWarUpdateWeeklyRewards>
{
	public bool IsAddPrevious; //Field offset: 0x48
	public bool IsAddCurrent; //Field offset: 0x49
	public int PreviousWeek; //Field offset: 0x4C
	public int CurrentWeek; //Field offset: 0x50
	public int PreviousIsoYear; //Field offset: 0x54
	public int CurrentIsoYear; //Field offset: 0x58

	[JsonConstructor]
	public DataRequestGuildWarUpdateWeeklyRewards() { }

	public DataRequestGuildWarUpdateWeeklyRewards(int previousWeek, int currentWeek, bool isAddPrevious, bool isAddCurrent, int previousIsoYear, int currentIsoYear) { }

}

