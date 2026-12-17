namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonLiveOpsPanel : BaseElement
{
	[SerializeField]
	private TimerBarUI timer; //Field offset: 0x30
	[SerializeField]
	private LootItem lootItem; //Field offset: 0x38
	[SerializeField]
	private TextMeshProUGUI progressBarText; //Field offset: 0x40
	[SerializeField]
	private Slider progressBar; //Field offset: 0x48
	[SerializeField]
	private RectTransform infoButton; //Field offset: 0x50
	[SerializeField]
	private SummonLiveOpsAlert liveOpsAlert; //Field offset: 0x58
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x60
	private IFeatureSummon _featureSummon; //Field offset: 0x68
	private IFeatureTimer _featureTimer; //Field offset: 0x70
	private IConfigLiveOpsEvent _liveOpsConfig; //Field offset: 0x78
	private string _eventId; //Field offset: 0x80

	public SummonLiveOpsPanel() { }

	private void FeatureSummonOnOnSummon(IDataEventSummon obj) { }

	public void InfoButtonCLick() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(string eventId) { }

	private void UpdateProgressBar() { }

	private void UpdateText() { }

}

