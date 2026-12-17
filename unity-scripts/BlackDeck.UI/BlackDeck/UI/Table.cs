using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class Table : MonoBehaviour, ILayoutElement
{
	private readonly List<TableCell> _cells;

	[SerializeField]
	private Vector2 defaultCellSize;

	[SerializeField]
	private Vector2 fixedTableSize;

	[SerializeField]
	private Color[] rowColors;

	[SerializeField]
	private Color[] columnColors;

	private Vector2 _size;

	private Vector2 _cellSize;

	public float minWidth => 0f;

	public float preferredWidth => 0f;

	public float flexibleWidth => 0f;

	public float minHeight => 0f;

	public float preferredHeight => 0f;

	public float flexibleHeight => 0f;

	public int layoutPriority => 0;

	public void Setup(string[,] data)
	{
	}

	public void Clear()
	{
	}

	public void CalculateLayoutInputHorizontal()
	{
	}

	public void CalculateLayoutInputVertical()
	{
	}
}
