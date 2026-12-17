using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class RarityLabelPanel : BaseElement
{
	[Serializable]
	public class RarityCardLabel
	{
		public ConfigEnums.RarityType rarityType;

		public string label;

		public Color color;
	}

	[Serializable]
	public class RarityEquipmentLabel
	{
		public EquipmentRarity rarityType;

		public string label;

		public Color color;
	}

	[Serializable]
	public class RaritySkillLabel
	{
		public ConfigEnums.AbilityRarityType rarityType;

		public string label;

		public Color color;
	}

	[SerializeField]
	private TMP_Text labelText;

	[SerializeField]
	private Image coloredImage;

	[SerializeField]
	private RarityCardLabel[] rarities;

	[SerializeField]
	private RarityEquipmentLabel[] raritiesEquipment;

	[SerializeField]
	private RaritySkillLabel[] skillRarities;

	[SerializeField]
	private ConfigEnums.RarityType selectedRarity;

	private bool _isCard;

	private void OnEnable()
	{
	}

	public void Setup(ConfigEnums.RarityType rarity)
	{
	}

	public void Setup(EquipmentRarity rarity)
	{
	}

	public void Setup(ConfigEnums.AbilityRarityType rarity)
	{
	}

	public void Setup(IDeckCard deckCard)
	{
	}

	public void OnInfoClick()
	{
	}
}
