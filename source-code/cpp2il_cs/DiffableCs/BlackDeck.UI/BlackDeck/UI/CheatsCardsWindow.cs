namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CheatsCardsWindow : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<DynamicElement`2<CardUI, ICardBase>, Boolean> <>9__15_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<DynamicElement`2<CardUI, ICardBase>, String> <>9__15_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDeckCard, Int32> <>9__25_0; //Field offset: 0x18
		[Nullable(0)]
		public static Func<IDeckCard, Int32> <>9__25_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <GetCards>b__25_0(IDeckCard c) { }

		[NullableContext(0)]
		internal int <GetCards>b__25_1(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <OnApplyTap>b__15_0(DynamicElement<CardUI, ICardBase> c) { }

		[NullableContext(0)]
		internal string <OnApplyTap>b__15_1(DynamicElement<CardUI, ICardBase> c) { }

	}

	[SerializeField]
	protected ScrollRect scroll; //Field offset: 0x118
	[SerializeField]
	protected CheatCardsDynamicGrid cheatCardsDynamicGrid; //Field offset: 0x120
	[SerializeField]
	private TMP_InputField inputField; //Field offset: 0x128
	[SerializeField]
	[Space]
	private FilterSparringPitCardPopUp filterPopUp; //Field offset: 0x130
	[SerializeField]
	private FilterStateButton filterStateButton; //Field offset: 0x138
	private IFeatureCheats _featureCheats; //Field offset: 0x140
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x148
	private List<IDeckCard> _cards; //Field offset: 0x150
	private string _searchName; //Field offset: 0x158
	private CardFilter _cardFilter; //Field offset: 0x160

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CheatsCardsWindow() { }

	private void ApplyFilters() { }

	public virtual WindowType get_WindowType() { }

	private List<IDeckCard> GetCards() { }

	public virtual void Hide(bool animated = true) { }

	public void OnApplyTap() { }

	private void OnCardTap(CardUI card) { }

	private void OnCardTypeChanged(CardTypes cardType) { }

	public virtual void OnCreate() { }

	private void OnEndEdit(string value) { }

	private void OnFilterChanged(CardFilter cardFilter) { }

	private void OnFilterPopUpClose() { }

	public void OnFilterTap() { }

	protected virtual void ResetWindow() { }

	public void Setup() { }

	private void SetupFilterButton() { }

}

