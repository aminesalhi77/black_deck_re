using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class PackageInfoPopUp : AnimationTopBarBaseWindow<PackageInfoData>, ISubWindow
{
	[SerializeField]
	private RectTransform panelParent;

	[SerializeField]
	private GameObject claimButton;

	[SerializeField]
	private GameObject buyButton;

	[SerializeField]
	private GameObject okButton;

	[SerializeField]
	private TextMeshProUGUI buyButtonText;

	[SerializeField]
	private TextMeshProUGUI label;

	[SerializeField]
	private SliderPanel limitSlider;

	[SerializeField]
	[Space]
	private TMP_Text lockButtonLabel;

	[SerializeField]
	private TimerBarUI lockTimer;

	[SerializeField]
	private GameObject timeState;

	[SerializeField]
	private GameObject lockButton;

	[SerializeField]
	private AdBubbleTimerReduce adBubble;

	[SerializeField]
	private ConditionButton conditionButton;

	private IAssets _assets;

	private IModuleConfigCards _cards;

	private IFeaturePackage _featurePackage;

	private IFeatureShopPacks _featureShopPacks;

	private IFeatureRewards _featureRewards;

	private IFeatureTimer _featureTimer;

	private IFeatureAdRewards _featureAdRewards;

	private IFeatureCardSkins _featureCardSkins;

	private UniTask _adRewardTask;

	private PoolElement _contentPanel;

	private readonly List<LootItem> _lootItems;

	private int _amount;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	private void SetupLoot()
	{
	}

	private void SetupCard()
	{
	}

	private void SetupItem()
	{
	}

	private void SetupPackage()
	{
	}

	private void State(int count)
	{
	}

	private void SetupLockState()
	{
	}

	private void Setup()
	{
	}

	private IReadOnlyList<IDataModelItem> GenerateLoot(int count)
	{
		return null;
	}

	private void SetTopPanel(IReadOnlyList<IDataModelItem> loots)
	{
	}

	public void OnButtonClick()
	{
	}

	public override void OnBack()
	{
	}

	public void OnCloseClick()
	{
	}

	public void OnAdBubbleClick()
	{
	}

	private void SetupSlider(int count)
	{
	}

	private void Setup(int amount)
	{
	}

	private void OnValueChangedHandler(int value)
	{
	}

	private void OnTimerUpdate()
	{
	}

	private bool IsAdBubbleAvailable()
	{
		return false;
	}
}
