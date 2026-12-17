using UnityEngine;

namespace BlackDeck;

public interface IConfigTempleRaidingStage
{
	string DoorId { get; }

	Vector2Int FieldSize { get; }

	string LootPackage { get; }

	Color BackgroundColor { get; }
}
