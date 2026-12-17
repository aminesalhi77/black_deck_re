using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GodsCardInfoPanel : PoolElement
{
	[SerializeField]
	private CardTitlePanel cardTitlePanel;

	[SerializeField]
	private UnitTypeIcon unitTypeIcon;

	[SerializeField]
	private GodCard godCard;

	[SerializeField]
	private GodStars stars;

	[SerializeField]
	private CardSkillsPanel upgradeSkillsPanel;

	[SerializeField]
	private CardInfoStatsPanel cardInfoStatsPanel;

	[SerializeField]
	private TMP_Text healthText;

	[SerializeField]
	private TMP_Text factorText;

	[SerializeField]
	private TMP_Text activeSkillLevelText;

	[SerializeField]
	private TMP_Text activeSkillText;

	[SerializeField]
	private GameObject godState;

	[SerializeField]
	private GameObject altarState;

	[SerializeField]
	private GameObject skillsState;

	[SerializeField]
	private GameObject godGoodState;

	[SerializeField]
	private GameObject godBadState;

	[SerializeField]
	private RectTransform totalStatInfoTransform;

	[SerializeField]
	private RectTransform infoButtonRect;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureCardInfo _featureCardInfo;

	private IDeckCard _deckCard;

	private bool _isGod;

	private IAbilitiesObjects _skillData;

	private ConfigEnums.AbilitySlot _slotType;

	private int _level;

	private bool _isOneLevel;

	public override void OnCreate()
	{
	}

	public void Setup(IDeckCard deckCard, CardInfoViewMode viewMode)
	{
	}

	public override void ResetElement()
	{
	}

	public void OnCardIconTap()
	{
	}

	public void OnTotalStatInfoShow()
	{
	}

	public void OnInfoTap()
	{
	}

	public void SetAltarCurrentHealth(int altarCurrentHealth)
	{
	}

	private void RefreshInfo()
	{
	}

	private void OnCardChanged(IDeckCard deckCard, bool isUpdateAutoEquipDeck)
	{
	}
}
