namespace BlackDeck;

public interface IDataEventGuildWarRewardClaimed : IDataEventBase, IEventBase
{
	int Amount { get; }

	string Source { get; }

	bool IsOffenseMvp { get; }

	bool IsDefenseMvp { get; }
}
