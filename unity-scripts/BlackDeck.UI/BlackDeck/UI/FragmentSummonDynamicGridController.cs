using System.Collections.Generic;

namespace BlackDeck.UI;

public class FragmentSummonDynamicGridController : ICustomCellSize
{
	private IReadOnlyList<IConfigCard> _cards;

	private bool _isLocked;

	private int _groupIndex;

	private float _cellSize;

	public IReadOnlyList<IConfigCard> Cards => null;

	public bool IsLocked => false;

	public int GroupIndex => 0;

	public float CellSize => 0f;

	public FragmentSummonDynamicGridController(IReadOnlyList<IConfigCard> cards, int groupIndex, bool isLocked, float height)
	{
	}

	public void UpdateController(IReadOnlyList<IConfigCard> cards)
	{
	}
}
