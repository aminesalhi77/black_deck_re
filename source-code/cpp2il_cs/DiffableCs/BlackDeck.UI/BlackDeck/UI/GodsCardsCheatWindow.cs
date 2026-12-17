namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GodsCardsCheatWindow : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, Int32> <>9__4_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, Int32> <>9__4_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<DynamicElement`2<CardUI, ICardBase>, Boolean> <>9__6_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<DynamicElement`2<CardUI, ICardBase>, String> <>9__6_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <OnApplyTap>b__6_0(DynamicElement<CardUI, ICardBase> c) { }

		[NullableContext(0)]
		internal string <OnApplyTap>b__6_1(DynamicElement<CardUI, ICardBase> c) { }

		[NullableContext(0)]
		internal int <Setup>b__4_0(IDeckCard c) { }

		[NullableContext(0)]
		internal int <Setup>b__4_1(IDeckCard c) { }

	}

	[SerializeField]
	protected ScrollRect scroll; //Field offset: 0x118
	[SerializeField]
	protected GodsCheatCardsDynamicGrid godsCheatCardsDynamicGrid; //Field offset: 0x120

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GodsCardsCheatWindow() { }

	public virtual WindowType get_WindowType() { }

	public virtual void Hide(bool animated = true) { }

	public void OnApplyTap() { }

	private void OnCardTap(CardUI card) { }

	protected virtual void ResetWindow() { }

	public void Setup() { }

}

