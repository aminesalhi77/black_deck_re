namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TutorialStepConfig", menuName = "ScriptableObject/Tutorial/Step", order = 101)]
[Nullable(0)]
[NullableContext(1)]
internal sealed class ConfigTutorialStep : BaseConfig, IConfigTutorialStep, IConfigTutorialBase
{
	[Header("Conditions")]
	[SerializeField]
	[Tooltip("Место в котором должен сработать шаг")]
	internal TutorialPlace conditionPlace; //Field offset: 0x18
	[SerializeField]
	[Tooltip("Фаза необходимая для данного шага")]
	internal TutorialPhase conditionPhase; //Field offset: 0x1C
	[SerializeField]
	[Tooltip("Фича которая должна быть разлочена")]
	internal LockFeature lockFeature; //Field offset: 0x20
	[SerializeField]
	internal GameMode conditionGameMode; //Field offset: 0x24
	[SerializeField]
	[Tooltip("Элементы которые нужно выделить на экране")]
	internal int conditionBattleTurn; //Field offset: 0x28
	[SerializeField]
	[Tooltip("Уровень на котором покажется тутор")]
	internal int conditionStage; //Field offset: 0x2C
	[SerializeField]
	[Tooltip("Rank")]
	internal int conditionRank; //Field offset: 0x30
	[SerializeField]
	internal int conditionLastStage; //Field offset: 0x34
	[SerializeField]
	internal string conditionClaimMission; //Field offset: 0x38
	[SerializeField]
	internal string conditionNotClaimedMission; //Field offset: 0x40
	[SerializeField]
	internal string conditionNotCompleteMission; //Field offset: 0x48
	[SerializeField]
	internal bool conditionCheckIsBanned; //Field offset: 0x50
	[SerializeField]
	internal bool conditionIsHaveGuild; //Field offset: 0x51
	[SerializeField]
	internal bool conditionIsAvailableGuildWars; //Field offset: 0x52
	[SerializeField]
	internal GuildRoleAction conditionGuildRole; //Field offset: 0x54
	[SerializeField]
	internal bool conditionIsChampion; //Field offset: 0x58
	[SerializeField]
	internal bool conditionIsCurrentWarChampion; //Field offset: 0x59
	[SerializeField]
	internal bool conditionIsCheckAutoChampions; //Field offset: 0x5A
	[SerializeField]
	internal ConditionTutorialCard conditionExistCard; //Field offset: 0x60
	[SerializeField]
	internal ConditionTutorialCards conditionCards; //Field offset: 0x68
	[SerializeField]
	internal List<String> conditionAutoEquipDecks; //Field offset: 0x70
	[SerializeField]
	internal TutorialStepCustomCondition customConditionType; //Field offset: 0x78
	[Header("Настройки")]
	[SerializeField]
	[Space]
	[Tooltip("Режим канваса на шаге")]
	internal RenderMode canvasMode; //Field offset: 0x7C
	[SerializeField]
	[Space]
	[Tooltip("Элементы которые нужно выделить на экране")]
	internal ConfigTutorialStepItem[] items; //Field offset: 0x80
	[SerializeField]
	[Tooltip("Элементы которые нужно выделить на экране")]
	internal float showDelay; //Field offset: 0x88
	[SerializeField]
	[Space]
	[Tooltip("Текст в центре экрана")]
	internal string infoText; //Field offset: 0x90
	[SerializeField]
	[Tooltip("Позиция текста в центре экрана")]
	internal Vector2 infoPosition; //Field offset: 0x98
	[SerializeField]
	[Tooltip("Подсказка")]
	internal string tooltipText; //Field offset: 0xA0
	[SerializeField]
	[Tooltip("Позиция подсказки")]
	internal Vector2 tooltipPosition; //Field offset: 0xA8
	[SerializeField]
	[Space]
	internal Vector3 scaleOverride; //Field offset: 0xB0
	[SerializeField]
	[Space]
	[Tooltip("Останавливать ли время в бою")]
	internal bool battlePause; //Field offset: 0xBC
	[SerializeField]
	[Tooltip("Задержка перед остановкой времени в бою")]
	internal float battlePauseDelay; //Field offset: 0xC0
	[SerializeField]
	[Tooltip("Кастомная логика и моментальное завершение шага")]
	internal ConfigTutorialCustomLogicBase customLogic; //Field offset: 0xC8
	[Header("Условие завершения")]
	[SerializeField]
	[Space]
	[Tooltip("Нужно ли нажать для продолжения на фон")]
	internal bool pressToComplete; //Field offset: 0xD0
	[SerializeField]
	internal TutorialPlace conditionCompletePlace; //Field offset: 0xD4
	[SerializeField]
	internal TutorialPhase conditionCompletePhase; //Field offset: 0xD8
	[SerializeField]
	internal ConfigTutorialStep conditionNotSkipStep; //Field offset: 0xE0
	[SerializeField]
	internal int skipStep; //Field offset: 0xE8
	[SerializeField]
	internal bool longTapEnabled; //Field offset: 0xEC
	[SerializeField]
	internal bool skipIfNoItems; //Field offset: 0xED
	[SerializeField]
	internal bool completeAllIfNotError; //Field offset: 0xEE
	[SerializeField]
	[Space]
	internal bool resetAll; //Field offset: 0xEF
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0xF0

	private override bool BlackDeck.IConfigTutorialStep.BattlePause
	{
		private get { } //Length: 8
	}

	private override float BlackDeck.IConfigTutorialStep.BattlePauseDelay
	{
		private get { } //Length: 8
	}

	private override RenderMode BlackDeck.IConfigTutorialStep.CanvasMode
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialStep.CompleteAllIfNotError
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<String> BlackDeck.IConfigTutorialStep.ConditionAutoEquipDecks
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigTutorialStep.ConditionBattleTurn
	{
		private get { } //Length: 8
	}

	private override IConditionTutorialCards BlackDeck.IConfigTutorialStep.ConditionCards
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialStep.ConditionCheckIsBanned
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigTutorialStep.ConditionClaimMission
	{
		private get { } //Length: 8
	}

	private override TutorialPhase BlackDeck.IConfigTutorialStep.ConditionCompletePhase
	{
		private get { } //Length: 8
	}

	private override TutorialPlace BlackDeck.IConfigTutorialStep.ConditionCompletePlace
	{
		private get { } //Length: 8
	}

	private override IConditionTutorialCard BlackDeck.IConfigTutorialStep.ConditionExistCard
	{
		private get { } //Length: 8
	}

	private override GameMode BlackDeck.IConfigTutorialStep.ConditionGameMode
	{
		private get { } //Length: 8
	}

	private override GuildRoleAction BlackDeck.IConfigTutorialStep.ConditionGuildRole
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialStep.ConditionIsAvailableGuildWars
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialStep.ConditionIsChampion
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialStep.ConditionIsCheckAutoChampions
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialStep.ConditionIsCurrentWarChampion
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialStep.ConditionIsHaveGuild
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigTutorialStep.ConditionNotClaimedMission
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigTutorialStep.ConditionNotCompleteMission
	{
		private get { } //Length: 8
	}

	private override IConfigTutorialStep BlackDeck.IConfigTutorialStep.ConditionNotSkipStep
	{
		private get { } //Length: 8
	}

	private override TutorialPhase BlackDeck.IConfigTutorialStep.ConditionPhase
	{
		private get { } //Length: 8
	}

	private override TutorialPlace BlackDeck.IConfigTutorialStep.ConditionPlace
	{
		private get { } //Length: 8
	}

	private override TutorialStepCustomCondition BlackDeck.IConfigTutorialStep.CustomConditionType
	{
		private get { } //Length: 8
	}

	private override IConfigTutorialCustomLogic BlackDeck.IConfigTutorialStep.CustomLogic
	{
		private get { } //Length: 8
	}

	private override Vector2 BlackDeck.IConfigTutorialStep.InfoPosition
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigTutorialStep.InfoText
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IConfigTutorialItem> BlackDeck.IConfigTutorialStep.Items
	{
		private get { } //Length: 8
	}

	private override LockFeature BlackDeck.IConfigTutorialStep.LockFeature
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialStep.LongTapEnabled
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialStep.PressToComplete
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialStep.ResetAll
	{
		private get { } //Length: 8
	}

	private override Vector3 BlackDeck.IConfigTutorialStep.ScaleOverride
	{
		private get { } //Length: 12
	}

	private override float BlackDeck.IConfigTutorialStep.ShowDelay
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialStep.SkipInNoItems
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigTutorialStep.SkipStep
	{
		private get { } //Length: 8
	}

	private override Vector2 BlackDeck.IConfigTutorialStep.TooltipPosition
	{
		private get { } //Length: 8
	}

	private override string BlackDeck.IConfigTutorialStep.TooltipText
	{
		private get { } //Length: 8
	}

	public override int ConditionLastStage
	{
		 get { } //Length: 8
	}

	public override int ConditionRank
	{
		 get { } //Length: 8
	}

	public override int ConditionStage
	{
		 get { } //Length: 8
	}

	public private override string Id
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override string Name
	{
		 get { } //Length: 8
	}

	public ConfigTutorialStep() { }

	private override bool BlackDeck.IConfigTutorialStep.get_BattlePause() { }

	private override float BlackDeck.IConfigTutorialStep.get_BattlePauseDelay() { }

	private override RenderMode BlackDeck.IConfigTutorialStep.get_CanvasMode() { }

	private override bool BlackDeck.IConfigTutorialStep.get_CompleteAllIfNotError() { }

	private override IReadOnlyList<String> BlackDeck.IConfigTutorialStep.get_ConditionAutoEquipDecks() { }

	private override int BlackDeck.IConfigTutorialStep.get_ConditionBattleTurn() { }

	private override IConditionTutorialCards BlackDeck.IConfigTutorialStep.get_ConditionCards() { }

	private override bool BlackDeck.IConfigTutorialStep.get_ConditionCheckIsBanned() { }

	private override string BlackDeck.IConfigTutorialStep.get_ConditionClaimMission() { }

	private override TutorialPhase BlackDeck.IConfigTutorialStep.get_ConditionCompletePhase() { }

	private override TutorialPlace BlackDeck.IConfigTutorialStep.get_ConditionCompletePlace() { }

	private override IConditionTutorialCard BlackDeck.IConfigTutorialStep.get_ConditionExistCard() { }

	private override GameMode BlackDeck.IConfigTutorialStep.get_ConditionGameMode() { }

	private override GuildRoleAction BlackDeck.IConfigTutorialStep.get_ConditionGuildRole() { }

	private override bool BlackDeck.IConfigTutorialStep.get_ConditionIsAvailableGuildWars() { }

	private override bool BlackDeck.IConfigTutorialStep.get_ConditionIsChampion() { }

	private override bool BlackDeck.IConfigTutorialStep.get_ConditionIsCheckAutoChampions() { }

	private override bool BlackDeck.IConfigTutorialStep.get_ConditionIsCurrentWarChampion() { }

	private override bool BlackDeck.IConfigTutorialStep.get_ConditionIsHaveGuild() { }

	private override string BlackDeck.IConfigTutorialStep.get_ConditionNotClaimedMission() { }

	private override string BlackDeck.IConfigTutorialStep.get_ConditionNotCompleteMission() { }

	private override IConfigTutorialStep BlackDeck.IConfigTutorialStep.get_ConditionNotSkipStep() { }

	private override TutorialPhase BlackDeck.IConfigTutorialStep.get_ConditionPhase() { }

	private override TutorialPlace BlackDeck.IConfigTutorialStep.get_ConditionPlace() { }

	private override TutorialStepCustomCondition BlackDeck.IConfigTutorialStep.get_CustomConditionType() { }

	private override IConfigTutorialCustomLogic BlackDeck.IConfigTutorialStep.get_CustomLogic() { }

	private override Vector2 BlackDeck.IConfigTutorialStep.get_InfoPosition() { }

	private override string BlackDeck.IConfigTutorialStep.get_InfoText() { }

	private override IReadOnlyList<IConfigTutorialItem> BlackDeck.IConfigTutorialStep.get_Items() { }

	private override LockFeature BlackDeck.IConfigTutorialStep.get_LockFeature() { }

	private override bool BlackDeck.IConfigTutorialStep.get_LongTapEnabled() { }

	private override bool BlackDeck.IConfigTutorialStep.get_PressToComplete() { }

	private override bool BlackDeck.IConfigTutorialStep.get_ResetAll() { }

	private override Vector3 BlackDeck.IConfigTutorialStep.get_ScaleOverride() { }

	private override float BlackDeck.IConfigTutorialStep.get_ShowDelay() { }

	private override bool BlackDeck.IConfigTutorialStep.get_SkipInNoItems() { }

	private override int BlackDeck.IConfigTutorialStep.get_SkipStep() { }

	private override Vector2 BlackDeck.IConfigTutorialStep.get_TooltipPosition() { }

	private override string BlackDeck.IConfigTutorialStep.get_TooltipText() { }

	public override int get_ConditionLastStage() { }

	public override int get_ConditionRank() { }

	public override int get_ConditionStage() { }

	[CompilerGenerated]
	public override string get_Id() { }

	public override string get_Name() { }

	public override void Init() { }

	[CompilerGenerated]
	private void set_Id(string value) { }

	public virtual string ToString() { }

}

