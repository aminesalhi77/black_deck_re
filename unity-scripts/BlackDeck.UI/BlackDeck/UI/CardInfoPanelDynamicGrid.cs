using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class CardInfoPanelDynamicGrid : DynamicGrid<CardInfoPanel, IDeckCard>
{
	private bool _isShowRewardState;

	public CardInfoViewMode ViewMode { get; set; }

	protected override string ElementPoolTag => null;

	protected override DynamicElement<CardInfoPanel, IDeckCard> CreateDynamicElement()
	{
		return null;
	}

	public void Setup(IEnumerable<IDeckCard> controllers, int maxVisibleCount, Vector2 newCellSize)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetShowRewardState(bool isShowRewardState)
	{
	}
}
