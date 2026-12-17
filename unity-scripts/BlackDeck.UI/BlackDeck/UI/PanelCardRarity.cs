using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class PanelCardRarity : BaseElement
{
	[Serializable]
	public class PanelCardRarityState
	{
		public ConfigEnums.RarityType rarity;

		public GameObject rarityState;

		public GameObject foilState;

		[HideInInspector]
		public bool isFoilState;
	}

	[Space]
	[SerializeField]
	private GameObject frame;

	[SerializeField]
	[Space]
	private Image frameImage;

	[SerializeField]
	[Space]
	private GameObject labelPanel;

	[SerializeField]
	[Space]
	private TMP_Text labelText;

	[SerializeField]
	[Space]
	private RectTransform labelMainRect;

	[SerializeField]
	private RectTransform labelBackgroundRect;

	[SerializeField]
	private RectTransform labelRect;

	[Space]
	[SerializeField]
	private Image labelBackground;

	[Space]
	[SerializeField]
	private PanelCardRarityState[] rarityStates;

	private ConfigEnums.RarityType? _rarity;

	private EquipmentRarity? _equipmentRarity;

	public GameObject GetFrame => null;

	public override void OnCreate()
	{
	}

	public void Setup(IDeckCard deckCard)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetupFrameColor(Color color)
	{
	}

	public void Setup(ConfigEnums.RarityType rarity, bool isFoil = false)
	{
	}

	private void SetFrame(ConfigEnums.RarityType rarity, bool isFoil = false)
	{
	}

	private void UpdateLabelSize()
	{
	}

	public void OnInfoClick()
	{
	}
}
