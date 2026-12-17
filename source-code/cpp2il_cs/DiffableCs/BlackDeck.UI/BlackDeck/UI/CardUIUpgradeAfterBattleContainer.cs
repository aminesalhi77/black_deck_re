namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardUIUpgradeAfterBattleContainer : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair`2<String, ICardLevelProgress>, Int32> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <Setup>b__5_0(KeyValuePair<String, ICardLevelProgress> u) { }

	}

	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x30
	[SerializeField]
	private Transform cardsRoot; //Field offset: 0x38
	private readonly List<CardUIUpgradeAfterBattle> _items; //Field offset: 0x40

	public Transform CardsRoot
	{
		 get { } //Length: 8
	}

	public CardUIUpgradeAfterBattleContainer() { }

	public Transform get_CardsRoot() { }

	public void PlayUpgradeCardsAnimations() { }

	public virtual void ResetElement() { }

	public void Setup(Dictionary<String, ICardLevelProgress> upgradeValues, bool isShowDamage) { }

}

