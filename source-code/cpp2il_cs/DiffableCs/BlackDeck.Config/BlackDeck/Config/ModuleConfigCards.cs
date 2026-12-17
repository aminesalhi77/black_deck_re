namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal class ModuleConfigCards : IModuleConfigCards
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigCard, Boolean> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <SetCards>b__14_0(IConfigCard card) { }

	}

	private readonly IConfigGlobal _configGlobal; //Field offset: 0x10
	private readonly string _simpleCardInfoTag; //Field offset: 0x18
	private readonly string _hideUiTag; //Field offset: 0x20
	private readonly Dictionary<String, IConfigCard> _cardsById; //Field offset: 0x28
	private readonly Dictionary<String, IConfigCard> _cardsByLowerId; //Field offset: 0x30
	private readonly Dictionary<String, IConfigCard> _bossesById; //Field offset: 0x38
	private readonly Dictionary<String, IConfigCard> _heroesById; //Field offset: 0x40
	private readonly Dictionary<String, IConfigCard> _unitsById; //Field offset: 0x48
	private readonly Dictionary<String, IConfigCard> _campaignSpecialUnitsById; //Field offset: 0x50
	private readonly Dictionary<String, IConfigCard> _towerSpecialUnitsId; //Field offset: 0x58
	private readonly Dictionary<String, IConfigCard> _transformationsById; //Field offset: 0x60
	private readonly Dictionary<String, IConfigCard> _godsById; //Field offset: 0x68
	private readonly Dictionary<String, IConfigCard> _altarsById; //Field offset: 0x70
	private readonly List<IConfigCard> _configCards; //Field offset: 0x78

	public override IReadOnlyList<IConfigCard> GetCardsConfigs
	{
		 get { } //Length: 80
	}

	public ModuleConfigCards(ref IConfigGlobal configGlobal) { }

	private void AddCardData(Dictionary<String, IConfigCard> dictionary, IReadOnlyList<IConfigCard> cards) { }

	public override IReadOnlyList<IConfigCard> get_GetCardsConfigs() { }

	public override IConfigCard GetCardData(string id) { }

	private IConfigCard GetCardDataByListDictionary(IReadOnlyDictionary<String, IConfigCard> dictionary, string id) { }

	public override IConfigCard GetCardDataByLowerId(string id) { }

	public override IConfigCard GetTowerSpecialUnitCardData(string id) { }

	public override IConfigCard GetTransformationCardData(string id) { }

	public override bool IsHideUI(IConfigCard configCard) { }

	public override bool IsShowSpecialCardInfo(IConfigCard configCard) { }

	private void SetCards() { }

}

