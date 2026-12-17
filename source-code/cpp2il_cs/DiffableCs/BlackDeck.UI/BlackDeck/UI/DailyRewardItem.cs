namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DailyRewardItem : GameItem
{
	[SerializeField]
	private GameObject selectedState; //Field offset: 0x158
	[SerializeField]
	private GameObject checkState; //Field offset: 0x160
	[SerializeField]
	private GameObject dayState; //Field offset: 0x168
	[SerializeField]
	private GameObject collectState; //Field offset: 0x170
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x178
	[SerializeField]
	private GameObject disableState; //Field offset: 0x180
	[SerializeField]
	private GameObject lightState; //Field offset: 0x188
	[SerializeField]
	private GameObject lightParticlesState; //Field offset: 0x190
	[SerializeField]
	private GameObject rarityFrameState; //Field offset: 0x198
	[SerializeField]
	private Image rarityFrameImage; //Field offset: 0x1A0
	[SerializeField]
	[Space]
	private AdBubbleTimerReduce adBubble; //Field offset: 0x1A8
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x1B0
	private IDataModelItem _inItem; //Field offset: 0x1B8
	private bool _isSelectedState; //Field offset: 0x1C0
	private Action<IDataModelItem> _onShowReward; //Field offset: 0x1C8

	public DailyRewardItem() { }

	public void OnTap() { }

	public virtual void ResetElement() { }

	public void SetDisableState(bool isDisableState) { }

	public void SetLightState(bool isLightState) { }

	public void SetRarityFrameColor(Color colorFrame) { }

	public void SetRarityFrameState(bool isRarityFrame) { }

	public void SetSelectedState(bool isSelectedState) { }

	public void SetTitleText(string text) { }

	public void Setup(IDataModelItem inItem, Action<IDataModelItem> onShowReward) { }

	public void ShowAdBubble(bool enable, string text, bool isAdTicket, UnityAction onClick) { }

}

