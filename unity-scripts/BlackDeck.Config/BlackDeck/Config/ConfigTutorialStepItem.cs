using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal sealed class ConfigTutorialStepItem : IConfigTutorialItem
{
	[SerializeField]
	[Tooltip("Идентификатор элемента ( нужно смотреть в ui)")]
	internal string id;

	[Space]
	[SerializeField]
	internal bool autoPosition;

	[Tooltip("Вид стрелки")]
	[SerializeField]
	[Header("Стрелка")]
	internal ConfigEnums.TutorialArrowType arrowType;

	[Tooltip("Направление стрелки")]
	[SerializeField]
	internal ConfigEnums.TutorialArrowDirection arrowDirection;

	[Tooltip("Смещение стрелки")]
	[SerializeField]
	internal Vector2 arrowPosition;

	[Tooltip("Текст возле стрелки")]
	[SerializeField]
	[Header("Текст")]
	internal string infoText;

	[Tooltip("Смещение плашки с текстом")]
	[SerializeField]
	internal Vector2 infoPosition;

	[SerializeField]
	[Tooltip("Можно ли нажать на этот элемент")]
	[Space]
	internal bool canInteract;

	[SerializeField]
	[Header("Условие завершения")]
	[Tooltip("Нужно ли нажать на этот элемент чтобы продолжить")]
	internal bool pressToComplete;

	[SerializeField]
	[Header("Может ли отсутствовать элемент")]
	[Tooltip("Будет ли этот элемент пропущен, если его нет")]
	internal bool mayBeMissing;

	string IConfigTutorialItem.ID => null;

	bool IConfigTutorialItem.AutoPosition => false;

	ConfigEnums.TutorialArrowType IConfigTutorialItem.ArrowType => ConfigEnums.TutorialArrowType.None;

	ConfigEnums.TutorialArrowDirection IConfigTutorialItem.ArrowDirection => ConfigEnums.TutorialArrowDirection.None;

	Vector2 IConfigTutorialItem.ArrowPosition => default;

	string IConfigTutorialItem.InfoText => null;

	Vector2 IConfigTutorialItem.InfoPosition => default;

	bool IConfigTutorialItem.CanInteract => false;

	bool IConfigTutorialItem.PressToComplete => false;

	bool IConfigTutorialItem.MayBeMissing => false;
}
