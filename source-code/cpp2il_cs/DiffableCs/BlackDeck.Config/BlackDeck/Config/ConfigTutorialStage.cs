namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "TutorialStageConfig", menuName = "ScriptableObject/Tutorial/Stage", order = 101)]
[Nullable(0)]
[NullableContext(1)]
internal sealed class ConfigTutorialStage : BaseConfig, IConfigTutorialStage, IConfigTutorialBase
{
	[SerializeField]
	[Tooltip("Главная цепочка туторов")]
	internal bool isMain; //Field offset: 0x18
	[SerializeField]
	[Tooltip("Шаги в stage. Выполняются последовательно.")]
	internal ConfigTutorialStep[] steps; //Field offset: 0x20
	[SerializeField]
	[Tooltip("Стартовые шаги. Тутор может начаться с этих шагов.")]
	internal ConfigTutorialStep[] stepStart; //Field offset: 0x28
	[SerializeField]
	[Tooltip("Шаг после которого stage сохраняется как пройденный (может быть не последний шаг в stage)")]
	internal ConfigTutorialStep stepSave; //Field offset: 0x30
	[Header("Уровень")]
	[SerializeField]
	[Tooltip("Переопределяет настройки уровня если активен данный stage")]
	internal CampaignStage stageSettings; //Field offset: 0x38
	[SerializeField]
	[Tooltip("Список предметов, которые должны выпасть в этом шаге, лут компании или призыв")]
	internal List<DataLootConfig> stageResultLoot; //Field offset: 0x40
	[SerializeField]
	[Tooltip("Уровень игрока который игрок должен получить на данном шаге")]
	internal int stageResultLevel; //Field offset: 0x48
	[SerializeField]
	[Tooltip("Ходы для бота")]
	internal List<ConfigTutorialStageBattleTurn> stageTurns; //Field offset: 0x50
	[SerializeField]
	[Tooltip("Переопределять id карточек в декбилдере под разные ситуации")]
	internal OverrideCardItemId overrideCardItemId; //Field offset: 0x58
	[SerializeField]
	[Tooltip("Относится к туторам гильдии")]
	internal bool isGuild; //Field offset: 0x5C
	[SerializeField]
	[Tooltip("Относится к определенному действию в гильдии")]
	internal GuildRoleAction guildRoleAction; //Field offset: 0x60
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x68

	private override GuildRoleAction BlackDeck.IConfigTutorialStage.GuildRoleAction
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialStage.IsGuild
	{
		private get { } //Length: 8
	}

	private override bool BlackDeck.IConfigTutorialStage.IsMain
	{
		private get { } //Length: 8
	}

	private override OverrideCardItemId BlackDeck.IConfigTutorialStage.OverrideCardItemId
	{
		private get { } //Length: 8
	}

	private override int BlackDeck.IConfigTutorialStage.StageResultLevel
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IDataLootConfig> BlackDeck.IConfigTutorialStage.StageResultLoot
	{
		private get { } //Length: 8
	}

	private override IConfigCampaignStage BlackDeck.IConfigTutorialStage.StageSettings
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IConfigTutorialStageBattleTurn> BlackDeck.IConfigTutorialStage.StageTurns
	{
		private get { } //Length: 8
	}

	private override IReadOnlyList<IConfigTutorialStep> BlackDeck.IConfigTutorialStage.Steps
	{
		private get { } //Length: 8
	}

	private override IConfigTutorialStep BlackDeck.IConfigTutorialStage.StepSave
	{
		private get { } //Length: 8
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

	public override IReadOnlyList<IConfigTutorialStep> StepsStart
	{
		 get { } //Length: 8
	}

	public ConfigTutorialStage() { }

	private override GuildRoleAction BlackDeck.IConfigTutorialStage.get_GuildRoleAction() { }

	private override bool BlackDeck.IConfigTutorialStage.get_IsGuild() { }

	private override bool BlackDeck.IConfigTutorialStage.get_IsMain() { }

	private override OverrideCardItemId BlackDeck.IConfigTutorialStage.get_OverrideCardItemId() { }

	private override int BlackDeck.IConfigTutorialStage.get_StageResultLevel() { }

	private override IReadOnlyList<IDataLootConfig> BlackDeck.IConfigTutorialStage.get_StageResultLoot() { }

	private override IConfigCampaignStage BlackDeck.IConfigTutorialStage.get_StageSettings() { }

	private override IReadOnlyList<IConfigTutorialStageBattleTurn> BlackDeck.IConfigTutorialStage.get_StageTurns() { }

	private override IReadOnlyList<IConfigTutorialStep> BlackDeck.IConfigTutorialStage.get_Steps() { }

	private override IConfigTutorialStep BlackDeck.IConfigTutorialStage.get_StepSave() { }

	[CompilerGenerated]
	public override string get_Id() { }

	public override string get_Name() { }

	public override IReadOnlyList<IConfigTutorialStep> get_StepsStart() { }

	public override void Init() { }

	[CompilerGenerated]
	private void set_Id(string value) { }

	public virtual string ToString() { }

}

