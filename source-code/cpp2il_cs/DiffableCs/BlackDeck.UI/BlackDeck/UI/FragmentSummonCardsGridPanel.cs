namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class FragmentSummonCardsGridPanel : PoolElement
{
	private const string CompletedLocalizationKey = "Windows.Summon.FragmentPanel.Completed"; //Field offset: 0x0
	private const string UnlockedLocalizationKey = "Windows.Summon.FragmentPanel.Unlocked"; //Field offset: 0x0
	[SerializeField]
	private TMP_Text headerRankText; //Field offset: 0x50
	[SerializeField]
	private TMP_Text headerTitleText; //Field offset: 0x58
	[SerializeField]
	private GameObject headerRankLabel; //Field offset: 0x60
	[SerializeField]
	private GameObject headerTitleLabel; //Field offset: 0x68
	[SerializeField]
	private RectTransform headerRect; //Field offset: 0x70
	[SerializeField]
	[Space(10)]
	private RectTransform gridTransform; //Field offset: 0x78
	private readonly List<FragmentSummonCard> _cards; //Field offset: 0x80

	public IReadOnlyList<FragmentSummonCard> Cards
	{
		 get { } //Length: 8
	}

	public FragmentSummonCardsGridPanel() { }

	public IReadOnlyList<FragmentSummonCard> get_Cards() { }

	public virtual void ResetElement() { }

	public void Setup(FragmentSummonDynamicGridController gridDynamic) { }

	private void SetupHeader(bool showRankPanel, bool showTitlePanel) { }

}

