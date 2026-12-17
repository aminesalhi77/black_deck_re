using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SummonButtonsPanel : BaseElement
{
	[SerializeField]
	private SummonButton summonAdButton;

	[SerializeField]
	private SummonButton summon1Button;

	[SerializeField]
	private SummonButton summon10Button;

	[SerializeField]
	private GameObject summonAdButtonState;

	[SerializeField]
	private GameObject summonAdLightState;

	[SerializeField]
	private GameObject summon10ButtonState;

	[SerializeField]
	private GameObject summon10LightState;

	[SerializeField]
	[Space]
	private GameObject discountRightButton;

	[SerializeField]
	private TMP_Text discountRightButtonText;

	[SerializeField]
	private float summonButtonSize;

	[SerializeField]
	[Space]
	private SummonShardBar summonShardBar;

	private IFeatureSummon _featureSummon;

	private IFeatureAdRewards _featureAdRewards;

	private IFeatureResources _featureResources;

	private string _summonType;

	private string _summonName;

	private string _summonNName;

	private bool _isAdRewardAvailable;

	private bool _isSummonAdButtonState;

	private bool _isChipShow;

	private bool _isPurchaseChipsForGems;

	private const int SUMMON_COUNT = 1;

	private const int SUMMON_COUNT_N = 10;

	public SummonButton Summon1Button => null;

	public SummonButton Summon10Button => null;

	public SummonButton SummonAdButton => null;

	public bool IsAdButtonAvailable => false;

	public override void OnCreate()
	{
	}

	public void Setup(string summonType)
	{
	}

	public override void ResetElement()
	{
	}

	public void UpdateAdButton()
	{
	}

	public void OnSummonAdButtonTap()
	{
	}

	public void OnSummon1ButtonTap(bool forceChip)
	{
	}

	public void OnSummon10ButtonTap(bool forceChip)
	{
	}

	public bool GetForceChip()
	{
		return false;
	}

	public void RequestSummon(int amount, bool isRewardAd = false, bool forceChip = false)
	{
	}

	private void RequestSummonFromGems10()
	{
	}

	private void ShowNotEnoughResources(int amount)
	{
	}
}
