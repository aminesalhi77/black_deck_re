namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarManageDeckPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__16_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__16_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__16_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <GetDeckCards>b__16_0(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <GetDeckCards>b__16_1(IDeckCard c) { }

		[NullableContext(0)]
		internal bool <GetDeckCards>b__16_2(IDeckCard c) { }

	}

	[SerializeField]
	private TMP_Text deckPowerText; //Field offset: 0x30
	[SerializeField]
	private TMP_Text deckNameText; //Field offset: 0x38
	[SerializeField]
	private AutoEquipPanel autoEquipPanel; //Field offset: 0x40
	[SerializeField]
	private GuildWarManageDecksCardsPanel cardsPanel; //Field offset: 0x48
	private string _deckId; //Field offset: 0x50
	private DeckType _deckType; //Field offset: 0x58
	private IReadOnlyList<String> _availableTags; //Field offset: 0x60
	private bool _isGods; //Field offset: 0x68
	private IFeatureDecks _featureDecks; //Field offset: 0x70
	private IFeatureGodsDecks _featureGodsDecks; //Field offset: 0x78
	private IFeatureAutoEquipDeck _featureAutoEquipDeck; //Field offset: 0x80

	public GuildWarManageDeckPanel() { }

	private IReadOnlyList<IDeckCard> GetDeckCards() { }

	private void OnAutoEquipDeck(string changedDeckId) { }

	public void OnAutoEquipTap() { }

	public virtual void OnCreate() { }

	private void OnDeckChanged(string changedDeckId) { }

	public void OnEditTap() { }

	public virtual void ResetElement() { }

	public void Setup(string deckId, DeckType deckType, IReadOnlyList<String> availableTags) { }

	private void UpdateDeckName() { }

	private void UpdateDeckPower() { }

	private void UpdateInfo() { }

}

