using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Data;

internal class RectPlacement
{
	private readonly int _limit;

	private readonly Vector2Int _size;

	private readonly Vector2Int[] _items;

	private readonly Vector2Int _step;

	private readonly IReadOnlyList<bool>? _field;

	private int _counter;

	public RectPlacement(Vector2Int size, Vector2Int[] items, int limit, IGameRandom random, IReadOnlyList<bool> field = null)
	{
	}

	public Vector2Int[] GetRandomPlacement(IGameRandom random)
	{
		return null;
	}

	public Vector2Int[] ShufflePlacement(IEnumerable<Vector2Int> positions, IGameRandom random)
	{
		return null;
	}

	private Vector2Int[] FindPlacements()
	{
		return null;
	}

	private bool TryPlaceRectangles(int[] field, int index, ref Vector2Int[] currentPlacement)
	{
		return false;
	}

	private bool CanPlace(int[] field, Vector2Int item, int startX, int startY)
	{
		return false;
	}

	private void Place(int[] field, Vector2Int item, int startX, int startY, bool set)
	{
	}

	private bool CheckField(Vector2Int position, Vector2Int size)
	{
		return false;
	}
}
