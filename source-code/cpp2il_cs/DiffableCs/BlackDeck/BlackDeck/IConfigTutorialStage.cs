namespace BlackDeck;

[NullableContext(1)]
public interface IConfigTutorialStage : IConfigTutorialBase
{

	public GuildRoleAction GuildRoleAction
	{
		 get { } //Length: 0
	}

	public bool IsGuild
	{
		 get { } //Length: 0
	}

	public bool IsMain
	{
		 get { } //Length: 0
	}

	public OverrideCardItemId OverrideCardItemId
	{
		 get { } //Length: 0
	}

	public int StageResultLevel
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> StageResultLoot
	{
		 get { } //Length: 0
	}

	public IConfigCampaignStage StageSettings
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigTutorialStageBattleTurn> StageTurns
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigTutorialStep> Steps
	{
		 get { } //Length: 0
	}

	public IConfigTutorialStep StepSave
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigTutorialStep> StepsStart
	{
		 get { } //Length: 0
	}

	public GuildRoleAction get_GuildRoleAction() { }

	public bool get_IsGuild() { }

	public bool get_IsMain() { }

	public OverrideCardItemId get_OverrideCardItemId() { }

	public int get_StageResultLevel() { }

	public IReadOnlyList<IDataLootConfig> get_StageResultLoot() { }

	public IConfigCampaignStage get_StageSettings() { }

	public IReadOnlyList<IConfigTutorialStageBattleTurn> get_StageTurns() { }

	public IReadOnlyList<IConfigTutorialStep> get_Steps() { }

	public IConfigTutorialStep get_StepSave() { }

	public IReadOnlyList<IConfigTutorialStep> get_StepsStart() { }

}

