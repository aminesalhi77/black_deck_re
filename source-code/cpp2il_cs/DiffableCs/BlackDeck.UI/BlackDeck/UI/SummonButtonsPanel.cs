namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonButtonsPanel : BaseElement
{
	private const int SUMMON_COUNT_N = 10; //Field offset: 0x0
	private const int SUMMON_COUNT = 1; //Field offset: 0x0
	[SerializeField]
	private SummonButton summonAdButton; //Field offset: 0x30
	[SerializeField]
	private SummonButton summon1Button; //Field offset: 0x38
	[SerializeField]
	private SummonButton summon10Button; //Field offset: 0x40
	[SerializeField]
	private GameObject summonAdButtonState; //Field offset: 0x48
	[SerializeField]
	private GameObject summonAdLightState; //Field offset: 0x50
	[SerializeField]
	private GameObject summon10ButtonState; //Field offset: 0x58
	[SerializeField]
	private GameObject summon10LightState; //Field offset: 0x60
	[SerializeField]
	[Space]
	private GameObject discountRightButton; //Field offset: 0x68
	[SerializeField]
	private TMP_Text discountRightButtonText; //Field offset: 0x70
	[SerializeField]
	private float summonButtonSize; //Field offset: 0x78
	[SerializeField]
	[Space]
	private SummonShardBar summonShardBar; //Field offset: 0x80
	private IFeatureSummon _featureSummon; //Field offset: 0x88
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x90
	private IFeatureResources _featureResources; //Field offset: 0x98
	private string _summonType; //Field offset: 0xA0
	private string _summonName; //Field offset: 0xA8
	private string _summonNName; //Field offset: 0xB0
	private bool _isAdRewardAvailable; //Field offset: 0xB8
	private bool _isSummonAdButtonState; //Field offset: 0xB9
	private bool _isChipShow; //Field offset: 0xBA
	private bool _isPurchaseChipsForGems; //Field offset: 0xBB

	public bool IsAdButtonAvailable
	{
		 get { } //Length: 32
	}

	public SummonButton Summon10Button
	{
		 get { } //Length: 8
	}

	public SummonButton Summon1Button
	{
		 get { } //Length: 8
	}

	public SummonButton SummonAdButton
	{
		 get { } //Length: 8
	}

	public SummonButtonsPanel() { }

	public bool get_IsAdButtonAvailable() { }

	public SummonButton get_Summon10Button() { }

	public SummonButton get_Summon1Button() { }

	public SummonButton get_SummonAdButton() { }

	public bool GetForceChip() { }

	public virtual void OnCreate() { }

	public void OnSummon10ButtonTap(bool forceChip) { }

	public void OnSummon1ButtonTap(bool forceChip) { }

	public void OnSummonAdButtonTap() { }

	public void RequestSummon(int amount, bool isRewardAd = false, bool forceChip = false) { }

	private void RequestSummonFromGems10() { }

	public virtual void ResetElement() { }

	public void Setup(string summonType) { }

	private void ShowNotEnoughResources(int amount) { }

	public void UpdateAdButton() { }

}

