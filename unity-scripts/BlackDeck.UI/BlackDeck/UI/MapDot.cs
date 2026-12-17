using UnityEngine;

namespace BlackDeck.UI;

public class MapDot : ICustomPosition
{
	public Vector2 Position { get; }

	public bool IsAnimation { get; set; }

	public MapDot(Vector2 position, bool isAnimation)
	{
	}
}
