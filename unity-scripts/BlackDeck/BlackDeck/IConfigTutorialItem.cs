using UnityEngine;

namespace BlackDeck;

public interface IConfigTutorialItem
{
	string ID { get; }

	bool AutoPosition { get; }

	ConfigEnums.TutorialArrowType ArrowType { get; }

	ConfigEnums.TutorialArrowDirection ArrowDirection { get; }

	Vector2 ArrowPosition { get; }

	string InfoText { get; }

	Vector2 InfoPosition { get; }

	bool CanInteract { get; }

	bool PressToComplete { get; }

	bool MayBeMissing { get; }
}
