using UnityEngine;

namespace BlackDeck.UI;

public class MapDotStage : ICustomPosition
{
	public Vector2 Position { get; }

	public int Index { get; }

	public ConfigEnums.GameMode Mode { get; }

	public MapDotStage(Vector2 position, int index, ConfigEnums.GameMode mode)
	{
	}
}
