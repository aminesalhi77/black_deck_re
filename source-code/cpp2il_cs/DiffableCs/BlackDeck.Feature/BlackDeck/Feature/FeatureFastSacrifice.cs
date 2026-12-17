namespace BlackDeck.Feature;

[Nullable(0)]
[NullableContext(1)]
public class FeatureFastSacrifice : FeatureBase, IFeatureFastSacrifice, IFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		[Nullable(0)]
		public IExpCard resource; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		[NullableContext(0)]
		internal bool <AddResource>b__0(ICardBase res) { }

	}

	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x10
	private IFeatureCardLevelUp _featureCardLevelUp; //Field offset: 0x18
	private IFeatureSparringPit _featureSparringPit; //Field offset: 0x20
	private IFeatureSettings _featureSettings; //Field offset: 0x28
	private DataFeatureCardCollection _dataFeatureCardCollection; //Field offset: 0x30
	private Dictionary<String, Int32> _fastSelectedDictionary; //Field offset: 0x38

	public override IReadOnlyDictionary<String, Int32> FastSelectedDictionary
	{
		 get { } //Length: 8
	}

	public FeatureFastSacrifice() { }

	private void AddCard(IDeckCard cardToUpgrade, IDeckCard deckCard, bool isRealSelection, ref List<ICardBase>& sacrifice) { }

	private void AddCardToSacrifice(IDeckCard cardToUpgrade, IDeckCard deckCard, bool isRealSelection, ref List<ICardBase>& sacrifice) { }

	private void AddResource(IDeckCard cardToUpgrade, IExpCard resource, bool isRealSelection, ref List<ICardBase>& sacrifice) { }

	private bool CanBeSacrificed(IDeckCard targetCard) { }

	public override IReadOnlyDictionary<String, Int32> get_FastSelectedDictionary() { }

	private bool IsMaxLevel(IDeckCard cardToUpgrade, List<ICardBase> selectedCards) { }

	public virtual void OnInitialized() { }

	private void RemoveCard(IDeckCard deckCard, bool isRealSelection, ref List<ICardBase>& sacrifice) { }

	private void RemoveExcess(IDeckCard cardToUpgrade, bool isRealSelection, List<ICardBase> selectedCards) { }

	public override void RemoveSelected(string key) { }

	public override void ResetFastSelect() { }

	public override IReadOnlyList<ICardBase> SelectCards(IDeckCard cardToUpgrade, IEnumerable<ICardBase> selected, IEnumerable<ICardBase> cards, IEnumerable<ICardBase> resources, bool isRealSelection = true) { }

}

