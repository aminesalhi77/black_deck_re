using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class LiveOpsRuleGrid : PoolElement
{
	[SerializeField]
	private GridLayoutGroup gridLayoutGroup;

	public float CellSizeX => 0f;

	public float CellSizeY => 0f;

	public void SetCellSize(Vector2 cellSize)
	{
	}

	public void SetConstraintCount(int count)
	{
	}
}
