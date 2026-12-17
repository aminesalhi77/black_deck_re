namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
[PoolIgnore]
public class CardHeroPreBattleUI : CardHeroUI
{
	[CompilerGenerated]
	private static Action<CardUI> OnCardPreBattleTap; //Field offset: 0x0
	private bool _isArenaPreBattle; //Field offset: 0x298

	public static event Action<CardUI> OnCardPreBattleTap
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public CardHeroPreBattleUI() { }

	[CompilerGenerated]
	public static void add_OnCardPreBattleTap(Action<CardUI> value) { }

	public void CardPreBattleTap() { }

	[CompilerGenerated]
	public static void remove_OnCardPreBattleTap(Action<CardUI> value) { }

	public virtual void Setup(ICardBase cardBaseData = null, bool isCollection = false, bool isUnitTypeState = false) { }

}

