namespace BlackDeck;

public interface IDataEventAdRewardsNotEnoughShowed : IDataEventBase, IEventBase
{
	int RefillAmount { get; }
}
