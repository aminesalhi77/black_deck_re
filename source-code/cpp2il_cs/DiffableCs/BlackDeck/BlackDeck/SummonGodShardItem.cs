namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class SummonGodShardItem : ISummonItem
{
	public readonly IConfigCard ConfigCard; //Field offset: 0x10
	public readonly int CurrentAmount; //Field offset: 0x18
	public readonly int ReceivedAmount; //Field offset: 0x1C
	public readonly int ProgressAmount; //Field offset: 0x20
	public readonly bool IsUnlocked; //Field offset: 0x24
	public readonly bool IsUpgrade; //Field offset: 0x25

	public SummonGodShardItem(IConfigCard configCard, int currentAmount, int receivedAmount, int progressAmount, bool isUnlocked, bool isUpgrade) { }

	public virtual string ToString() { }

}

