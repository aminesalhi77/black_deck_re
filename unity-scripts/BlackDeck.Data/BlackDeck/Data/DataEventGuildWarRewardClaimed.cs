namespace BlackDeck.Data;

public sealed class DataEventGuildWarRewardClaimed : IDataEventGuildWarRewardClaimed, IDataEventBase, IEventBase
{
	public int Amount { get; }

	public string Source { get; }

	public bool IsOffenseMvp { get; }

	public bool IsDefenseMvp { get; }

	public DataEventGuildWarRewardClaimed(int ammount, string source, bool isOffenseMvp, bool isDefenseMvp)
	{
	}
}
