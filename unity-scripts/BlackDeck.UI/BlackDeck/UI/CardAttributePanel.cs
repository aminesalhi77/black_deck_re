using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class CardAttributePanel : MonoBehaviour
{
	[SerializeField]
	private DownloadImage cardImage;

	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[SerializeField]
	private List<StatPanel> attributes;

	private IFeatureLevelUpEquipment _featureLevelUpEquipment;

	private IFeatureCardCollection _featureCardCollection;

	private IDeckCard _deckCard;

	private IDataModelEquipment _equipment;

	public void Setup(IDataModelEquipment equipment, IDeckCard? deckCard)
	{
	}

	public void ResetElement()
	{
	}

	private void OnEquipmentUpgradedHandler(IDeckCard card, bool isUpdateAutoEquipDeck)
	{
	}

	private void UpdateAttributes()
	{
	}

	private void UpdateStrengthAttribute(IDeckCard deckCardNext)
	{
	}

	private void UpdateStrengthText(string from, string to = null)
	{
	}

	private void UpdateCriticalDamageAttribute(IDeckCard deckCardNext)
	{
	}

	private void UpdateCriticalDamageText(float from, float to = 0f)
	{
	}

	private void UpdateCriticalChanceAttribute(IDeckCard deckCardNext)
	{
	}

	private void UpdateCriticalChanceText(float from, float to = 0f)
	{
	}

	private void SetStatPanel(StatPanel statPanel, string attributeName, string from, string to)
	{
	}
}
