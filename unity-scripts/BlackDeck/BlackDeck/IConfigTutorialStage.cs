using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigTutorialStage : IConfigTutorialBase
{
	IReadOnlyList<IConfigTutorialStep> Steps { get; }

	IReadOnlyList<IConfigTutorialStep> StepsStart { get; }

	IConfigTutorialStep StepSave { get; }

	IReadOnlyList<IDataLootConfig> StageResultLoot { get; }

	IConfigCampaignStage StageSettings { get; }

	int StageResultLevel { get; }

	IReadOnlyList<IConfigTutorialStageBattleTurn> StageTurns { get; }

	ConfigEnums.OverrideCardItemId OverrideCardItemId { get; }

	bool IsMain { get; }

	bool IsGuild { get; }

	ConfigEnums.GuildRoleAction GuildRoleAction { get; }
}
