namespace BlackDeck;

public class DataClaimDailyRewardEvent : IDataClaimDailyRewardEvent, IDataEventBase, IEventBase
{
	public int CurrentDay { get; set; }
}
