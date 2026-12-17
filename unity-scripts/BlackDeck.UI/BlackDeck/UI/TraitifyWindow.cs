using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TraitifyWindow : BaseWindowWithData<TraitifyWindowData>, ITopPanelWindow
{
	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private CardClassBackground background;

	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private DownloadImage cardImage;

	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[SerializeField]
	private StarsPanel starsPanel;

	[SerializeField]
	private TraitUpgrade traitUpgrade;

	[Space]
	[SerializeField]
	private UpgradeParamPanel strengthParamPanel;

	[SerializeField]
	private UpgradeParamPanel antiCritChanceParamPanel;

	[SerializeField]
	private UpgradeParamPanel antiCritDamageParamPanel;

	[Space]
	[SerializeField]
	private GameObject maxTextState;

	[SerializeField]
	private GameObject buttonNormalState;

	[SerializeField]
	private GameObject buttonMaxState;

	[SerializeField]
	private GameObject labelState;

	[SerializeField]
	private TMP_Text maxText;

	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	private TMP_Text resourceBonusText;

	[SerializeField]
	private SkillUpgradePanel skillUpgradePanel;

	[SerializeField]
	private SwapStateButton button;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureCardTraits _featureCardTraits;

	private IFeatureTutorial _featureTutorial;

	private bool _isMaxState;

	private int _maxLevel;

	private IDeckCard _upgradedCard;

	private SkillSlot _skillUpgradeSlot;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void OnVisible()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnTraitifyTap()
	{
	}

	public void OnInfoTap()
	{
	}

	private void UpdateInfo()
	{
	}

	private void SetupAbility(ConfigEnums.AbilitySlot slot)
	{
	}

	private void SetupParamPanel(BigNumber oldStat, BigNumber newStat, UpgradeParamPanel upgradeParamPanel, string format = "{0}")
	{
	}
}
