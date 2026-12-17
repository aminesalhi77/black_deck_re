namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
internal class RectPlacement
{
	private readonly int _limit; //Field offset: 0x10
	private readonly Vector2Int _size; //Field offset: 0x14
	private readonly Vector2Int[] _items; //Field offset: 0x20
	private readonly Vector2Int _step; //Field offset: 0x28
	[Nullable(2)]
	private readonly IReadOnlyList<Boolean> _field; //Field offset: 0x30
	private int _counter; //Field offset: 0x38

	public RectPlacement(Vector2Int size, Vector2Int[] items, int limit, IGameRandom random, IReadOnlyList<Boolean> field = null) { }

	private bool CanPlace(Int32[] field, Vector2Int item, int startX, int startY) { }

	private bool CheckField(Vector2Int position, Vector2Int size) { }

	private Vector2Int[] FindPlacements() { }

	public Vector2Int[] GetRandomPlacement(IGameRandom random) { }

	private void Place(Int32[] field, Vector2Int item, int startX, int startY, bool set) { }

	public Vector2Int[] ShufflePlacement(IEnumerable<Vector2Int> positions, IGameRandom random) { }

	private bool TryPlaceRectangles(Int32[] field, int index, ref Vector2Int[] currentPlacement) { }

}

