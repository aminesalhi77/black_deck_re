using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
[CreateAssetMenu(fileName = "TutorialStageConfig", menuName = "ScriptableObject/Tutorial/Stage", order = 101)]
internal sealed class ConfigTutorialStage : BaseConfig, IConfigTutorialStage, IConfigTutorialBase
{
	[SerializeField]
	[Tooltip("Главная цепочка туторов")]
	internal bool isMain;

	[SerializeField]
	[Tooltip("Шаги в stage. Выполняются последовательно.")]
	internal ConfigTutorialStep[] steps;

	[SerializeField]
	[Tooltip("Стартовые шаги. Тутор может начаться с этих шагов.")]
	internal ConfigTutorialStep[] stepStart;

	[SerializeField]
	[Tooltip("Шаг после которого stage сохраняется как пройденный (может быть не последний шаг в stage)")]
	internal ConfigTutorialStep stepSave;

	[Tooltip("Переопределяет настройки уровня если активен данный stage")]
	[SerializeField]
	[Header("Уровень")]
	internal CampaignStage stageSettings;

	[Tooltip("Список предметов, которые должны выпасть в этом шаге, лут компании или призыв")]
	[SerializeField]
	internal List<DataLootConfig> stageResultLoot;

	[Tooltip("Уровень игрока который игрок должен получить на данном шаге")]
	[SerializeField]
	internal int stageResultLevel;

	[SerializeField]
	[Tooltip("Ходы для бота")]
	internal List<ConfigTutorialStageBattleTurn> stageTurns;

	[Tooltip("Переопределять id карточек в декбилдере под разные ситуации")]
	[SerializeField]
	internal ConfigEnums.OverrideCardItemId overrideCardItemId;

	[SerializeField]
	[Tooltip("Относится к туторам гильдии")]
	internal bool isGuild;

	[SerializeField]
	[Tooltip("Относится к определенному действию в гильдии")]
	internal ConfigEnums.GuildRoleAction guildRoleAction;

	public string Name => null;

	public string Id { get; private set; }

	IReadOnlyList<IConfigTutorialStep> IConfigTutorialStage.Steps => null;

	public IReadOnlyList<IConfigTutorialStep> StepsStart => null;

	IConfigTutorialStep IConfigTutorialStage.StepSave => null;

	IConfigCampaignStage IConfigTutorialStage.StageSettings => null;

	IReadOnlyList<IDataLootConfig> IConfigTutorialStage.StageResultLoot => null;

	int IConfigTutorialStage.StageResultLevel => 0;

	IReadOnlyList<IConfigTutorialStageBattleTurn> IConfigTutorialStage.StageTurns => null;

	ConfigEnums.OverrideCardItemId IConfigTutorialStage.OverrideCardItemId => ConfigEnums.OverrideCardItemId.None;

	bool IConfigTutorialStage.IsMain => false;

	bool IConfigTutorialStage.IsGuild => false;

	ConfigEnums.GuildRoleAction IConfigTutorialStage.GuildRoleAction => ConfigEnums.GuildRoleAction.None;

	public override string ToString()
	{
		return null;
	}

	public void Init()
	{
	}
}
