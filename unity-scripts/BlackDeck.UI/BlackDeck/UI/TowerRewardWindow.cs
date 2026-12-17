using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class TowerRewardWindow : BaseBattleAutoCloseWindow<TowerRewardWindowData>
{
	[SerializeField]
	[Header("Unique")]
	private RectTransform itemsRoot;

	private readonly List<LootItem> _items;

	private IFeatureTower _featureTower;

	protected override void ResetWindow()
	{
	}

	public override void OnCreate()
	{
	}

	public override void Show(bool animated = true, bool noUseTimeScale = false)
	{
	}

	public override void Hide(bool animated = true)
	{
	}
}
