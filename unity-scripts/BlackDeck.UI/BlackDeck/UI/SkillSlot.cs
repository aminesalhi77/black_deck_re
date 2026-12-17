using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SkillSlot : PoolElement
{
	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject emptyState;

	[SerializeField]
	protected GameObject levelState;

	[SerializeField]
	protected GameObject maxLevelState;

	[SerializeField]
	private GameObject heroState;

	[SerializeField]
	private GameObject lockState;

	[SerializeField]
	private GameObject lockTextState;

	[SerializeField]
	private GameObject lockFoilState;

	[SerializeField]
	private TMP_Text levelText;

	[SerializeField]
	private TMP_Text lockText;

	[SerializeField]
	private DownloadImage iconImage;

	[SerializeField]
	private string levelString;

	[SerializeField]
	private SkillView defaultSkillView;

	[SerializeField]
	private SkillView heroSkillView;

	[SerializeField]
	private SkillView foilSkillView;

	[SerializeField]
	private SkillView traitSkillView;

	private IFeatureCardAbilityUpgrade _featureCardAbilityUpgrade;

	private IAbilitiesObjects _skillData;

	private ConfigEnums.AbilitySlot _slotType;

	private IDeckCard _deckCard;

	private bool _isHeroStateNotNull;

	private bool _isEmptyStateNotNull;

	private bool _isLockStateNotNull;

	private int _level;

	private bool _isOneLevel;

	protected bool IsLocked;

	private bool _isActiveState;

	protected int levelUp;

	private bool _isForceFirstLevelUpdate;

	public bool IsActiveState => false;

	public ConfigEnums.AbilitySlot SlotType => ConfigEnums.AbilitySlot.Attack;

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public virtual void Setup(IDeckCard deckCard, IAbilitiesObjects skillData, ConfigEnums.AbilitySlot slotType, int level, bool isOneLevel, bool isForceUnlock = false, bool isForceFirstLevelUpdate = false)
	{
	}

	public void OnShowInfo()
	{
	}
}
