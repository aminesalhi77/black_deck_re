namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
internal sealed class ConfigTutorialStepItem : IConfigTutorialItem
{
	[SerializeField]
	[Tooltip("Идентификатор элемента ( нужно смотреть в ui)")]
	internal string id; //Field offset: 0x10
	[SerializeField]
	[Space]
	internal bool autoPosition; //Field offset: 0x18
	[Header("Стрелка")]
	[SerializeField]
	[Tooltip("Вид стрелки")]
	internal TutorialArrowType arrowType; //Field offset: 0x1C
	[SerializeField]
	[Tooltip("Направление стрелки")]
	internal TutorialArrowDirection arrowDirection; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Смещение стрелки")]
	internal Vector2 arrowPosition; //Field offset: 0x24
	[Header("Текст")]
	[SerializeField]
	[Tooltip("Текст возле стрелки")]
	internal string infoText; //Field offset: 0x30
	[SerializeField]
	[Tooltip("Смещение плашки с текстом")]
	internal Vector2 infoPosition; //Field offset: 0x38
	[SerializeField]
	[Space]
	[Tooltip("Можно ли нажать на этот элемент")]
	internal bool canInteract; //Field offset: 0x40
	[Header("Условие завершения")]
	[SerializeField]
	[Tooltip("Нужно ли нажать на этот элемент чтобы продолжить")]
	internal bool pressToComplete; //Field offset: 0x41
	[Header("Может ли отсутствовать элемент")]
	[SerializeField]
	[Tooltip("Будет ли этот элемент пропущен, если его нет")]
	internal bool mayBeMissing; //Field offset: 0x42

	private override TutorialArrowDirection BlackDeck.IConfigTutorialItem.ArrowDirection
	{
		private get { } //Length: 8
	}

	private override Vector2 BlackDeck.IConfigTutorialItem.ArrowPosition
	{
		private get { } //Length: 8
	}

	private override TutorialArrowType BlackDeck.IConfigTutorialItem.ArrowType
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialItem.AutoPosition
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialItem.CanInteract
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigTutorialItem.ID
	{
		private get { } //Length: 8
	}

	private override Vector2 BlackDeck.IConfigTutorialItem.InfoPosition
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigTutorialItem.InfoText
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialItem.MayBeMissing
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialItem.PressToComplete
	{
		private get { } //Length: 8
	}

	public ConfigTutorialStepItem() { }

	private override TutorialArrowDirection BlackDeck.IConfigTutorialItem.get_ArrowDirection() { }

	private override Vector2 BlackDeck.IConfigTutorialItem.get_ArrowPosition() { }

	private override TutorialArrowType BlackDeck.IConfigTutorialItem.get_ArrowType() { }

	private override bool BlackDeck.IConfigTutorialItem.get_AutoPosition() { }

	private override bool BlackDeck.IConfigTutorialItem.get_CanInteract() { }

	private override string BlackDeck.IConfigTutorialItem.get_ID() { }

	private override Vector2 BlackDeck.IConfigTutorialItem.get_InfoPosition() { }

	private override string BlackDeck.IConfigTutorialItem.get_InfoText() { }

	private override bool BlackDeck.IConfigTutorialItem.get_MayBeMissing() { }

	private override bool BlackDeck.IConfigTutorialItem.get_PressToComplete() { }

}

