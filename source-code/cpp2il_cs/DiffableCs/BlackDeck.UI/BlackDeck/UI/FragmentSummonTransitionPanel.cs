namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FragmentSummonTransitionPanel : BaseElement
{
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0x30
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0x38
	private readonly string _fragmentShardFormat; //Field offset: 0x40

	public FragmentSummonTransitionPanel() { }

	public void Setup(IDeckCard deckCard) { }

}

