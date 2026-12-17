namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardBigIconPopUpData : WindowData
{
	[CompilerGenerated]
	private readonly IDeckCard <DeckCard>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsShowRewardState>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsDefaultCardSprite>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private readonly IConfigCardSkin <ConfigCardSkin>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsCardState>k__BackingField; //Field offset: 0x28

	public IConfigCardSkin ConfigCardSkin
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IDeckCard DeckCard
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsCardState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsDefaultCardSprite
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsShowRewardState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CardBigIconPopUpData(IDeckCard deckCard, bool isShowRewardState, bool isDefaultCardSprite) { }

	public CardBigIconPopUpData(IConfigCardSkin configCardSkin) { }

	[CompilerGenerated]
	public IConfigCardSkin get_ConfigCardSkin() { }

	[CompilerGenerated]
	public IDeckCard get_DeckCard() { }

	[CompilerGenerated]
	public bool get_IsCardState() { }

	[CompilerGenerated]
	public bool get_IsDefaultCardSprite() { }

	[CompilerGenerated]
	public bool get_IsShowRewardState() { }

}

