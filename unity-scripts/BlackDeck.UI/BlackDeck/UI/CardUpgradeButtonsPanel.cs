using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class CardUpgradeButtonsPanel : BaseElement
{
	[SerializeField]
	private GameObject levelUpButton;

	[SerializeField]
	private GameObject evolveButton;

	[SerializeField]
	private GameObject ascensionButton;

	[SerializeField]
	private GameObject equipButton;

	[SerializeField]
	private GameObject unEquipButton;

	[SerializeField]
	private GameObject makeFoilButton;

	[SerializeField]
	private GameObject promoteButton;

	[SerializeField]
	private GameObject traitButtonState;

	[Space]
	[SerializeField]
	private GameObject levelUpLockedButton;

	[SerializeField]
	private GameObject evolveLockedButton;

	[SerializeField]
	private GameObject ascensionLockedButton;

	[SerializeField]
	private GameObject equipLockedButton;

	[SerializeField]
	private GameObject unEquipLockedButton;

	[SerializeField]
	private GameObject makeFoilLockedButton;

	[SerializeField]
	[Space]
	private TMP_Text levelUpLockedText;

	[SerializeField]
	private TMP_Text evolveLockedText;

	[SerializeField]
	private TMP_Text ascensionLockedText;

	[SerializeField]
	private TMP_Text makeFoilLockedText;

	[Space]
	[SerializeField]
	private GameObject unEquipNormalState;

	[SerializeField]
	private RectTransform unEquipLockSparingPit;

	[SerializeField]
	private RectTransform evolveLockSparingPit;

	[SerializeField]
	private RectTransform levelUpLockSparingPit;

	[SerializeField]
	[Space]
	private GameObject levelUpNotification;

	[SerializeField]
	private GameObject promoteNotification;

	[SerializeField]
	private GameObject ascensionNotification;

	[SerializeField]
	private GameObject evolveNotification;

	[SerializeField]
	private GameObject foilNotification;

	[SerializeField]
	private GameObject traitNotification;

	private IFeatureSparringPit _featureSparringPit;

	private IFeatureFoil _featureFoil;

	private IFeatureCardAscension _featureCardAscension;

	private IFeatureCardEvolve _featureCardEvolve;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureGods _featureGods;

	private IFeatureGodsDecks _featureGodsDecks;

	private IFeatureCardTraits _featureCardTraits;

	private IFeatureRank _featureRank;

	private bool _isGods;

	private bool _isLevelUpLock;

	private bool _isEvolveLock;

	private IRankLock _levelUpLockRank;

	private IRankLock _evolveLockRank;

	private IRankLock _ascendLockRank;

	private IRankLock _foilLockRank;

	private bool _isLockSparringPit;

	private bool _isEquipLockFaction;

	private bool _isEquipLockHero;

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void Setup(IDeckCard deckCard, bool checkEquipHero, bool checkUnEquipHero, IReadOnlyList<string> checkEquipTags)
	{
	}

	private bool IsLockEquipState(IDeckCard deckCard, bool checkEquipHero, IReadOnlyList<string> checkEquipTags)
	{
		return false;
	}

	private bool IsLockUnEquipState(IDeckCard deckCard, bool checkUnEquipHero)
	{
		return false;
	}

	public void OnLevelUpLockedButtonClicked()
	{
	}

	public void OnEvolveLockedButtonClicked()
	{
	}

	public void OnAscensionLockedButtonClicked()
	{
	}

	public void OnMakeFoilLockedButtonClicked()
	{
	}

	public void OnEquipLockedButtonClicked()
	{
	}

	public void OnUnEquipLockedButtonClicked()
	{
	}

	public void UnEquipLockSparingPitClick()
	{
	}

	public void EvolveLockSparingPitClick()
	{
	}

	public void LevelUpLockSparingPitClick()
	{
	}
}
