namespace BlackDeck;

public interface IDataClaimDailyRewardEvent : IDataEventBase, IEventBase
{

	public int CurrentDay
	{
		 get { } //Length: 0
	}

	public int get_CurrentDay() { }

}

