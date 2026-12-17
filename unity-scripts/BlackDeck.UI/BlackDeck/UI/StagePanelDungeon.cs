using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class StagePanelDungeon : PoolElement
{
	private const string Localization = "Windows.LevelSelect.";

	[Space]
	[SerializeField]
	private TMP_Text costText;

	[SerializeField]
	private TMP_Text powerCount;

	[SerializeField]
	private TMP_Text stageName;

	[Space]
	[SerializeField]
	private GameObject block;

	[SerializeField]
	private GameObject fadeMask;

	[Space]
	[SerializeField]
	private DefaultButton button;

	[Space]
	[SerializeField]
	private RectTransform cardsRoot;

	[SerializeField]
	private GridLayoutGroup cardsGrid;

	[SerializeField]
	private RectTransform lootRoot;

	[Space]
	[SerializeField]
	private List<Image> panelBackground;

	[SerializeField]
	private List<Sprite> panelBackgroundImages;

	[SerializeField]
	[Space]
	private GameObject selectedState;

	[Space]
	[SerializeField]
	private GameObject debugInfoState;

	[SerializeField]
	private TMP_Text enemyPowerDebugInfo;

	private IFeatureResources _featureResources;

	private IFeaturePossibleLoot _featurePossibleLoot;

	private IFeatureRewards _featureRewards;

	private bool _isActive;

	private Action _action;

	private StageInfoCardUI _bossCardUI;

	private readonly List<LevelSelectLoot> _items;

	private bool _isSelected;

	public override void OnCreate()
	{
	}

	public void OnButtonClick()
	{
	}

	public void SetEnemiesCards(List<IDeckCard> cards)
	{
	}

	public void SetLabel(string text)
	{
	}

	public void SetCost(ConfigEnums.ResourceType energy, int cost)
	{
	}

	public void SetAction(Action action)
	{
	}

	public void SetPossibleLoot(IReadOnlyList<IDataModelItem> currencyItems, Dictionary<ConfigEnums.ResourceType, (int min, int max)> currencyCounts, IReadOnlyList<IDataModelItem> equipmentItems, string dungeonId, int posId)
	{
	}

	public void SetState(bool state)
	{
	}

	public void SetSelected(bool isSelected)
	{
	}

	private bool IsShowItem(IDataModelItem currencyItem)
	{
		return false;
	}

	private void SetInactive()
	{
	}

	private void SetActive()
	{
	}

	private void AddPacksByRarity(IReadOnlyList<IDataModelItem> items, ref int count, string spriteName, string dungeonId, int posId)
	{
	}

	private void AddPackItems(IReadOnlyList<IDataModelItem> items, ref int count, string spriteName, string dungeonId, int posId, Color color)
	{
	}

	private LevelSelectLoot GetLevelSelectLootTypeUI(string tag, ref int count)
	{
		return null;
	}

	private void ClearBossCard()
	{
	}

	private void ClearItems()
	{
	}

	public override void ResetElement()
	{
	}

	private void UpdateDebug(List<IDeckCard> cards)
	{
	}

	private string GetTooltipLocalizationKey(IEnumerable<IDataModelItem> items)
	{
		return null;
	}

	private string GetLootAccessoriesSprite(IEnumerable<IDataModelItem> items)
	{
		return null;
	}

	private int GetAccessoriesCode(IEnumerable<IDataModelItem> items)
	{
		return 0;
	}
}
