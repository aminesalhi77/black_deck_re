namespace BlackDeck.UI;

public class LiveOpsRuleGrid : PoolElement
{
	[Nullable(1)]
	[SerializeField]
	private GridLayoutGroup gridLayoutGroup; //Field offset: 0x50

	public float CellSizeX
	{
		 get { } //Length: 28
	}

	public float CellSizeY
	{
		 get { } //Length: 28
	}

	public LiveOpsRuleGrid() { }

	public float get_CellSizeX() { }

	public float get_CellSizeY() { }

	public void SetCellSize(Vector2 cellSize) { }

	public void SetConstraintCount(int count) { }

}

