namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonGodShardUpgradePanel : BaseElement
{
	[SerializeField]
	private CanvasGroup mainCanvas; //Field offset: 0x30
	[SerializeField]
	[Space]
	private TMP_Text amountPanelText; //Field offset: 0x38
	[SerializeField]
	private DownloadImage shardIcon; //Field offset: 0x40
	[SerializeField]
	[Space]
	private GameObject descriptionPanel; //Field offset: 0x48
	[SerializeField]
	private GameObject unlockPanel; //Field offset: 0x50
	[SerializeField]
	private TMP_Text unlockPanelText; //Field offset: 0x58
	[SerializeField]
	private GameObject upgradePanel; //Field offset: 0x60
	[SerializeField]
	private TMP_Text upgradePanelText; //Field offset: 0x68
	[SerializeField]
	private RectTransform arrowIcon; //Field offset: 0x70
	private IFeatureGods _featureGods; //Field offset: 0x78

	public CanvasGroup MainCanvas
	{
		 get { } //Length: 8
	}

	public SummonGodShardUpgradePanel() { }

	public CanvasGroup get_MainCanvas() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(SummonGodShardItem shardItem) { }

}

