namespace BlackDeck;

public interface IDataClaimDailyRewardEvent : IDataEventBase, IEventBase
{
	int CurrentDay { get; }
}
