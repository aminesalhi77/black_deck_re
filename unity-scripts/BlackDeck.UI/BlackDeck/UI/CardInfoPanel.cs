using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CardInfoPanel : PoolElement
{
	[CompilerGenerated]
	private static Action<IDeckCard> m_OnUpgradeSkills;

	[SerializeField]
	private DownloadImage cardIcon;

	[SerializeField]
	private CardTitlePanel cardTitlePanel;

	[SerializeField]
	private CardSkinNamePanel cardSkinNamePanel;

	[SerializeField]
	private CardSkinInfoPanel cardSkinInfoPanel;

	[SerializeField]
	private UnitTypeIcon unitTypeIcon;

	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[SerializeField]
	private LevelPanel levelPanel;

	[SerializeField]
	private RarityPanel rarityPanel;

	[SerializeField]
	private InfoBlock infoBlock;

	[SerializeField]
	private CardInfoStatsPanel cardInfoStatsPanel;

	[SerializeField]
	private FractionIcon fractionIcon;

	[SerializeField]
	private TraitIcon traitIcon;

	[SerializeField]
	private DownloadImage classIcon;

	[SerializeField]
	private InfoElement classInfoElement;

	[SerializeField]
	private InfoElement traitInfoElement;

	[SerializeField]
	private GameObject fractionIconState;

	[SerializeField]
	private GameObject skillUpgradeButtonState;

	[SerializeField]
	private GameObject skillUpgradeButtonLockState;

	[SerializeField]
	private GameObject classState;

	[SerializeField]
	private GameObject traitState;

	[SerializeField]
	private GameObject traitLockState;

	[SerializeField]
	private GameObject traitInfoState;

	[SerializeField]
	private GameObject traitStarParticlesState;

	[SerializeField]
	private TMP_Text skillUpgradeLockedText;

	[SerializeField]
	private GameObject alertState;

	[SerializeField]
	private ScaleAnim alertScaleAnim;

	[SerializeField]
	private Image zoomImage;

	[SerializeField]
	[Space]
	private FoilCardIcon foilCardIcon;

	[SerializeField]
	private GameObject foilState;

	[SerializeField]
	[Space]
	private GameObject favoritePanel;

	[SerializeField]
	private SwapStateButton setFavoriteButton;

	[Space]
	[SerializeField]
	private TribeIcon tribeIcon;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureEquipmentCollection _featureEquipmentCollection;

	private IFeatureCodex _featureCodex;

	private IFeatureFoil _featureFoil;

	private IFeatureCardTraits _featureCardTraits;

	private IFeatureCardSkins _featureCardSkins;

	private IFeatureBattle _featureBattle;

	private IFeatureRank _featureRank;

	private IDeckCard _deckCard;

	private CardInfoViewMode _viewMode;

	private IRankLock _skillUpgradeLockRank;

	private bool _isShowRewardState;

	private bool _isSupportFoil;

	private bool _isSupportSkins;

	private Tween _strengthTween;

	private Tween _strengthFoilTween;

	private Tween _powerTween;

	private const float AutoEquipmentDuration = 0.3f;

	public static event Action<IDeckCard> OnUpgradeSkills
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnCreate()
	{
	}

	public void Setup(IDeckCard deckCard, CardInfoViewMode viewMode)
	{
	}

	public override void ResetElement()
	{
	}

	private void RefreshInfo()
	{
	}

	public void UpdateAutoEquip()
	{
	}

	public void UpdateUpgradeSkillsNotification()
	{
	}

	public void SetShowRewardState(bool isShowRewardState)
	{
	}

	public void OnTotalStatInfoShow()
	{
	}

	public void OnCardIconTap()
	{
	}

	public void OnSkillUpgradeLockedButtonClicked()
	{
	}

	public void OnUpgradeSkillsTap()
	{
	}

	public void OnSetFavoriteTap()
	{
	}

	private void OpenCardBigIconPopUp()
	{
	}

	private void OnCardChanged(IDeckCard deckCard, bool isUpdateAutoEquipDeck)
	{
	}

	private void OnEquipUnEquipEquipmentChanged(IReadOnlyList<IDataModelEquipment> arg1, IReadOnlyList<IDataModelEquipment> arg2, string arg3, bool arg4, ConfigEnums.EquipUnEquipEquipmentEventSource source)
	{
	}

	private void StartAutoEquipmentAnimations()
	{
	}

	private void ResetAutoEquipmentAnimations()
	{
	}

	private void UpdateFavoritePanel()
	{
	}

	private void RefreshCardSkinInfo(bool isRewardState)
	{
	}
}
