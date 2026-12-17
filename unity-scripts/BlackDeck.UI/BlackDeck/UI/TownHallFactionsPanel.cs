using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TownHallFactionsPanel : BaseElement
{
	[Space]
	[SerializeField]
	private List<ConfigEnums.FractionType> fractionTypes;

	[SerializeField]
	private List<FractionSettings> fractionSettingsList;

	[SerializeField]
	private List<FractionElement> elements;

	[SerializeField]
	[Space]
	private TMP_Text leagueNameText;

	[SerializeField]
	private TMP_Text leagueBonusText;

	[SerializeField]
	private TMP_Text cupsCount;

	[SerializeField]
	[Space]
	private GameObject nonSelectPanel;

	[SerializeField]
	private GameObject selectPanel;

	[SerializeField]
	private GameObject upgradeButton;

	[SerializeField]
	private GameObject upgradeAltButton;

	[SerializeField]
	private GameObject maxLevelButton;

	[SerializeField]
	private GameObject prevLevelPanel;

	[SerializeField]
	private GameObject arrowPanel;

	[Space]
	[SerializeField]
	private TMP_Text selectedFractionName;

	[SerializeField]
	private TMP_Text prevLevel;

	[SerializeField]
	private TMP_Text prevBonus;

	[SerializeField]
	private TMP_Text level;

	[SerializeField]
	private TMP_Text levelBonus;

	[SerializeField]
	private TMP_Text price;

	[SerializeField]
	private TMP_Text priceAlt;

	[SerializeField]
	private ParticlePlay upFx;

	private IFeatureTownHall _featureTownHall;

	private IFeatureArena _featureArena;

	private IFeatureAlerts _featureAlerts;

	private FractionElement _selectedElement;

	private UniTask _upgrade;

	private const string BonusFormat = "<color=#5aff00>+{0}%</color>";

	private const string Level = "Windows.TownHall.Level";

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	private void SelectElement(FractionElement element)
	{
	}

	private void UpdateValues()
	{
	}

	private void Upgraded(ConfigEnums.FractionType fractionType)
	{
	}

	[UsedImplicitly]
	public void UpgradeButtonClick()
	{
	}

	[UsedImplicitly]
	public void UpgradeButtonAltClick()
	{
	}

	private void OnTownHallUpgraded(ConfigEnums.FractionType fractionType)
	{
	}

	private void SelectPanelState()
	{
	}

	private void OnDestroy()
	{
	}
}
