using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BattlePassLootPopUp : BaseWindowWithData<BattlePassLootPopUpData>
{
	[SerializeField]
	private GameItemLabel lootLabel;

	[SerializeField]
	private RectTransform panelParent;

	[Space]
	[Header("Action panel")]
	[SerializeField]
	private GameObject levelLockButtonState;

	[SerializeField]
	private TMP_Text levelLockText;

	[SerializeField]
	private GameObject passLockButtonState;

	[SerializeField]
	[Space]
	[Header("Ticket settings")]
	private GameObject ticketButtonState;

	[SerializeField]
	private Sprite defaultPassSprite;

	[SerializeField]
	private Color defaultPassColor;

	[SerializeField]
	private Sprite premiumPassSprite;

	[SerializeField]
	private Color premiumPassColor;

	[SerializeField]
	private TMP_Text ticketText;

	[SerializeField]
	private Image ticketImage;

	[SerializeField]
	[Space]
	[Header("VFX settings")]
	private ParticleSystem.MinMaxGradient defaultGradient;

	[SerializeField]
	private ParticleSystem.MinMaxGradient premiumGradient;

	private ILocalization _localization;

	private IAssets _assets;

	private IUI _ui;

	private ILootPackages _lootPackages;

	private IModuleConfigCards _cards;

	private IFeatureBattlePass _featureBattlePass;

	private IFeaturePossibleLoot _featurePossibleLoot;

	private IFeatureRewards _featureRewards;

	private PoolElement _contentPanel;

	private const string localizationKey = "Windows.BattlePassWindow";

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public void OnLockClick()
	{
	}

	public void OnGetClick()
	{
	}

	public override void ResetElement()
	{
	}

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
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

	private ParticleSystem.MinMaxGradient GetGradient()
	{
		return default;
	}
}
