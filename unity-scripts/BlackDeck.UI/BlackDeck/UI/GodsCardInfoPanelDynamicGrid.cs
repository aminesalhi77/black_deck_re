using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GodsCardInfoPanelDynamicGrid : DynamicGrid<GodsCardInfoPanel, IDeckCard>
{
	private int _altarCurrentHealth;

	public CardInfoViewMode ViewMode { get; set; }

	protected override string ElementPoolTag => null;

	protected override DynamicElement<GodsCardInfoPanel, IDeckCard> CreateDynamicElement()
	{
		return null;
	}

	public void Setup(IEnumerable<IDeckCard> controllers, int maxVisibleCount, Vector2 newCellSize)
	{
	}

	public override void ResetElement()
	{
	}

	public void SetAltarCurrentHealth(int altarCurrentHealth)
	{
	}
}
