namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelGuildWars
{

	public string CurrentWarId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelGuildWarDailyReward> DailyReward
	{
		 get { } //Length: 0
	}

	public bool IsNewWarAlert
	{
		 get { } //Length: 0
	}

	public long JoinDateTicks
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataModelGuildWarSeasonReward> SeasonRewards
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> UsedCards
	{
		 get { } //Length: 0
	}

	public long WarEnergyRefreshTimeTicks
	{
		 get { } //Length: 0
	}

	public string get_CurrentWarId() { }

	public IReadOnlyList<IDataModelGuildWarDailyReward> get_DailyReward() { }

	public bool get_IsNewWarAlert() { }

	public long get_JoinDateTicks() { }

	public IReadOnlyList<IDataModelGuildWarSeasonReward> get_SeasonRewards() { }

	public IReadOnlyList<String> get_UsedCards() { }

	public long get_WarEnergyRefreshTimeTicks() { }

}

