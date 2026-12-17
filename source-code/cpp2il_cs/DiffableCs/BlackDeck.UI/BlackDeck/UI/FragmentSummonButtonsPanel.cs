namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FragmentSummonButtonsPanel : BaseElement
{
	[SerializeField]
	private GameObject summonButton; //Field offset: 0x30
	[SerializeField]
	private GameObject lockedButton; //Field offset: 0x38
	[SerializeField]
	[Space]
	private TMP_Text lockedText; //Field offset: 0x40
	[SerializeField]
	private TMP_Text priceText; //Field offset: 0x48
	[SerializeField]
	[Space]
	private RectTransform lockedButtonRect; //Field offset: 0x50
	private IFeatureFragmentSummon _featureFragmentSummon; //Field offset: 0x58
	private readonly string _fragmentShardFormat; //Field offset: 0x60

	public FragmentSummonButtonsPanel() { }

	public virtual void ResetElement() { }

	public void Setup(IDeckCard deckCard) { }

	private void UpdatePrice(IConfigCard configCard) { }

}

