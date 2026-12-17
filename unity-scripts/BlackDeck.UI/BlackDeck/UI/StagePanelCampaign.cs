using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class StagePanelCampaign : PoolElement
{
	private const string Localization = "Windows.LevelSelect.";

	[Space]
	[SerializeField]
	private List<GameObject> itemMode;

	[SerializeField]
	private List<Image> setBackgrounds;

	[SerializeField]
	private List<DownloadImage> setIcon;

	[SerializeField]
	private DownloadImage itemIcon;

	[SerializeField]
	private Image setBorder;

	[SerializeField]
	[Space]
	private TMP_Text costText;

	[SerializeField]
	private TMP_Text stageName;

	[Space]
	[SerializeField]
	private GameObject stars;

	[SerializeField]
	private StarController starController;

	[Space]
	[SerializeField]
	private GameObject block;

	[SerializeField]
	private GameObject blockBoss;

	[SerializeField]
	private GameObject fadeMask;

	[Space]
	[SerializeField]
	private DefaultButton button;

	[SerializeField]
	[Space]
	private RectTransform iconRectTransform;

	[SerializeField]
	[Space]
	private RectTransform cardsRoot;

	[SerializeField]
	private GridLayoutGroup cardsGrid;

	[SerializeField]
	[Space]
	private GameObject setLootState;

	[SerializeField]
	[Space]
	private List<Image> panelBackground;

	[SerializeField]
	private List<Sprite> panelBackgroundImages;

	[Space]
	[SerializeField]
	private GameObject bossRibbon;

	[SerializeField]
	[Space]
	private GameObject selectedState;

	[SerializeField]
	[Space]
	private GameObject debugInfoState;

	[SerializeField]
	private TMP_Text enemyPowerDebugInfo;

	private bool _isActive;

	private Action _action;

	private readonly List<StageInfoCardUI> _enemyCards;

	private bool _isIconEquipment;

	private List<IDataModelEquipment> _equipments;

	private IDataModelEquipment _equipment;

	private bool _isSelected;

	public int Id { get; private set; }

	public void SetId(int id)
	{
	}

	public void OnButtonClick()
	{
	}

	public void OnIconButtonClick()
	{
	}

	public void SetEnemiesCards(List<IDeckCard> cards)
	{
	}

	public void SetEquipments(List<IDataModelEquipment> equipments)
	{
	}

	public void SetLabel(string text)
	{
	}

	public void SetCost(string text)
	{
	}

	public void SetAction(Action action)
	{
	}

	public void SetStars(int starsCount)
	{
	}

	public void SetSelected(bool isSelected)
	{
	}

	public void SetState(bool state)
	{
	}

	private void SetInactive()
	{
	}

	private void SetActive()
	{
	}

	private void Clear()
	{
	}

	public override void ResetElement()
	{
	}

	private void UpdateDebug(List<IDeckCard> cards)
	{
	}
}
