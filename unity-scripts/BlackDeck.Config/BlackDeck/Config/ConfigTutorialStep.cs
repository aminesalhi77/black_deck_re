using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
[CreateAssetMenu(fileName = "TutorialStepConfig", menuName = "ScriptableObject/Tutorial/Step", order = 101)]
internal sealed class ConfigTutorialStep : BaseConfig, IConfigTutorialStep, IConfigTutorialBase
{
	[Header("Conditions")]
	[Tooltip("Место в котором должен сработать шаг")]
	[SerializeField]
	internal TutorialPlace conditionPlace;

	[SerializeField]
	[Tooltip("Фаза необходимая для данного шага")]
	internal TutorialPhase conditionPhase;

	[SerializeField]
	[Tooltip("Фича которая должна быть разлочена")]
	internal ConfigEnums.LockFeature lockFeature;

	[SerializeField]
	internal ConfigEnums.GameMode conditionGameMode;

	[Tooltip("Элементы которые нужно выделить на экране")]
	[SerializeField]
	internal int conditionBattleTurn;

	[Tooltip("Уровень на котором покажется тутор")]
	[SerializeField]
	internal int conditionStage;

	[Tooltip("Rank")]
	[SerializeField]
	internal int conditionRank;

	[SerializeField]
	internal int conditionLastStage;

	[SerializeField]
	internal string conditionClaimMission;

	[SerializeField]
	internal string conditionNotClaimedMission;

	[SerializeField]
	internal string conditionNotCompleteMission;

	[SerializeField]
	internal bool conditionCheckIsBanned;

	[SerializeField]
	internal bool conditionIsHaveGuild;

	[SerializeField]
	internal bool conditionIsAvailableGuildWars;

	[SerializeField]
	internal ConfigEnums.GuildRoleAction conditionGuildRole;

	[SerializeField]
	internal bool conditionIsChampion;

	[SerializeField]
	internal bool conditionIsCurrentWarChampion;

	[SerializeField]
	internal bool conditionIsCheckAutoChampions;

	[SerializeField]
	internal ConditionTutorialCard conditionExistCard;

	[SerializeField]
	internal ConditionTutorialCards conditionCards;

	[SerializeField]
	internal List<string> conditionAutoEquipDecks;

	[SerializeField]
	internal TutorialStepCustomCondition customConditionType;

	[SerializeField]
	[Space]
	[Header("Настройки")]
	[Tooltip("Режим канваса на шаге")]
	internal RenderMode canvasMode;

	[Tooltip("Элементы которые нужно выделить на экране")]
	[Space]
	[SerializeField]
	internal ConfigTutorialStepItem[] items;

	[SerializeField]
	[Tooltip("Элементы которые нужно выделить на экране")]
	internal float showDelay;

	[Space]
	[Tooltip("Текст в центре экрана")]
	[SerializeField]
	internal string infoText;

	[Tooltip("Позиция текста в центре экрана")]
	[SerializeField]
	internal Vector2 infoPosition;

	[SerializeField]
	[Tooltip("Подсказка")]
	internal string tooltipText;

	[Tooltip("Позиция подсказки")]
	[SerializeField]
	internal Vector2 tooltipPosition;

	[SerializeField]
	[Space]
	internal Vector3 scaleOverride;

	[Tooltip("Останавливать ли время в бою")]
	[SerializeField]
	[Space]
	internal bool battlePause;

	[SerializeField]
	[Tooltip("Задержка перед остановкой времени в бою")]
	internal float battlePauseDelay;

	[Tooltip("Кастомная логика и моментальное завершение шага")]
	[SerializeField]
	internal ConfigTutorialCustomLogicBase customLogic;

	[Space]
	[SerializeField]
	[Header("Условие завершения")]
	[Tooltip("Нужно ли нажать для продолжения на фон")]
	internal bool pressToComplete;

	[SerializeField]
	internal TutorialPlace conditionCompletePlace;

	[SerializeField]
	internal TutorialPhase conditionCompletePhase;

	[SerializeField]
	internal ConfigTutorialStep conditionNotSkipStep;

	[SerializeField]
	internal int skipStep;

	[SerializeField]
	internal bool longTapEnabled;

	[SerializeField]
	internal bool skipIfNoItems;

	[SerializeField]
	internal bool completeAllIfNotError;

	[SerializeField]
	[Space]
	internal bool resetAll;

	TutorialPlace IConfigTutorialStep.ConditionPlace => TutorialPlace.Unknown;

	TutorialPhase IConfigTutorialStep.ConditionPhase => TutorialPhase.Unknown;

	ConfigEnums.LockFeature IConfigTutorialStep.LockFeature => ConfigEnums.LockFeature.None;

	ConfigEnums.GameMode IConfigTutorialStep.ConditionGameMode => ConfigEnums.GameMode.None;

	int IConfigTutorialStep.ConditionBattleTurn => 0;

	public int ConditionStage => 0;

	public int ConditionRank => 0;

	public int ConditionLastStage => 0;

	string IConfigTutorialStep.ConditionClaimMission => null;

	string IConfigTutorialStep.ConditionNotClaimedMission => null;

	string IConfigTutorialStep.ConditionNotCompleteMission => null;

	IConditionTutorialCard IConfigTutorialStep.ConditionExistCard => null;

	IConditionTutorialCards IConfigTutorialStep.ConditionCards => null;

	IReadOnlyList<string> IConfigTutorialStep.ConditionAutoEquipDecks => null;

	bool IConfigTutorialStep.ConditionCheckIsBanned => false;

	bool IConfigTutorialStep.ConditionIsHaveGuild => false;

	bool IConfigTutorialStep.ConditionIsAvailableGuildWars => false;

	ConfigEnums.GuildRoleAction IConfigTutorialStep.ConditionGuildRole => ConfigEnums.GuildRoleAction.None;

	bool IConfigTutorialStep.ConditionIsChampion => false;

	bool IConfigTutorialStep.ConditionIsCurrentWarChampion => false;

	bool IConfigTutorialStep.ConditionIsCheckAutoChampions => false;

	TutorialStepCustomCondition IConfigTutorialStep.CustomConditionType => TutorialStepCustomCondition.None;

	float IConfigTutorialStep.ShowDelay => 0f;

	RenderMode IConfigTutorialStep.CanvasMode => RenderMode.ScreenSpaceOverlay;

	IReadOnlyList<IConfigTutorialItem> IConfigTutorialStep.Items => null;

	string IConfigTutorialStep.InfoText => null;

	Vector2 IConfigTutorialStep.InfoPosition => default;

	string IConfigTutorialStep.TooltipText => null;

	Vector2 IConfigTutorialStep.TooltipPosition => default;

	Vector3 IConfigTutorialStep.ScaleOverride => default;

	bool IConfigTutorialStep.BattlePause => false;

	float IConfigTutorialStep.BattlePauseDelay => 0f;

	IConfigTutorialCustomLogic IConfigTutorialStep.CustomLogic => null;

	bool IConfigTutorialStep.PressToComplete => false;

	TutorialPlace IConfigTutorialStep.ConditionCompletePlace => TutorialPlace.Unknown;

	TutorialPhase IConfigTutorialStep.ConditionCompletePhase => TutorialPhase.Unknown;

	IConfigTutorialStep IConfigTutorialStep.ConditionNotSkipStep => null;

	int IConfigTutorialStep.SkipStep => 0;

	bool IConfigTutorialStep.LongTapEnabled => false;

	bool IConfigTutorialStep.SkipInNoItems => false;

	bool IConfigTutorialStep.CompleteAllIfNotError => false;

	bool IConfigTutorialStep.ResetAll => false;

	public string Name => null;

	public string Id { get; private set; }

	public void Init()
	{
	}

	public override string ToString()
	{
		return null;
	}
}
