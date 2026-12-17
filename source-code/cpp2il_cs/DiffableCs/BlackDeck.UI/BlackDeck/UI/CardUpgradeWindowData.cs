namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardUpgradeWindowData : WindowData
{
	[CompilerGenerated]
	private readonly ICardBase <CardBase>k__BackingField; //Field offset: 0x10

	public ICardBase CardBase
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public IDeckCard DeckCard
	{
		[NullableContext(2)]
		 get { } //Length: 72
	}

	[Nullable(2)]
	public IExpCard ExpCard
	{
		[NullableContext(2)]
		 get { } //Length: 72
	}

	public CardUpgradeWindowData(ICardBase cardBase) { }

	[CompilerGenerated]
	public ICardBase get_CardBase() { }

	[NullableContext(2)]
	public IDeckCard get_DeckCard() { }

	[NullableContext(2)]
	public IExpCard get_ExpCard() { }

}

