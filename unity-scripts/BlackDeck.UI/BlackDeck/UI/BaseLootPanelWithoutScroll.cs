using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class BaseLootPanelWithoutScroll : BaseElement
{
	[SerializeField]
	[Header("Base")]
	protected RectTransform lootRect;

	[SerializeField]
	protected LayoutElement layoutElement;

	[SerializeField]
	protected float baseHeight;

	[SerializeField]
	protected float extraRowHeight;

	[SerializeField]
	protected int lootInRow;

	protected readonly List<LootLinePanel> _lootLinePanels;

	protected readonly List<LootItem> _rewards;

	public int LootInRow => 0;

	protected float CalculateExtraHeight(int itemsCount)
	{
		return 0f;
	}

	protected void StartLootAnimation()
	{
	}

	public override void ResetElement()
	{
	}
}
