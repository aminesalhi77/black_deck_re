namespace BlackDeck;

public class SummonGodShardItem : ISummonItem
{
	public readonly IConfigCard ConfigCard;

	public readonly int CurrentAmount;

	public readonly int ReceivedAmount;

	public readonly int ProgressAmount;

	public readonly bool IsUnlocked;

	public readonly bool IsUpgrade;

	public SummonGodShardItem(IConfigCard configCard, int currentAmount, int receivedAmount, int progressAmount, bool isUnlocked, bool isUpgrade)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
