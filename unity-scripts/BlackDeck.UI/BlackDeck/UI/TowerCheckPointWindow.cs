using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TowerCheckPointWindow : BaseBattleAutoCloseWindow<TowerRewardWindowData>
{
	[SerializeField]
	[Header("Unique")]
	private RectTransform itemsRoot;

	[SerializeField]
	private TextMeshProUGUI labelText;

	[SerializeField]
	private GameObject towerIcon;

	private readonly List<LootItem> _items;

	private IFeatureTower _featureTower;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void Show(bool animated = true, bool noUseTimeScale = false)
	{
	}
}
