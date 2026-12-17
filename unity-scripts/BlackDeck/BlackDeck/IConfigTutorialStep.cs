using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IConfigTutorialStep : IConfigTutorialBase
{
	TutorialPlace ConditionPlace { get; }

	TutorialPhase ConditionPhase { get; }

	ConfigEnums.LockFeature LockFeature { get; }

	ConfigEnums.GameMode ConditionGameMode { get; }

	int ConditionBattleTurn { get; }

	int ConditionStage { get; }

	int ConditionRank { get; }

	int ConditionLastStage { get; }

	string ConditionClaimMission { get; }

	string ConditionNotClaimedMission { get; }

	string ConditionNotCompleteMission { get; }

	IConditionTutorialCard ConditionExistCard { get; }

	IConditionTutorialCards ConditionCards { get; }

	IReadOnlyList<string> ConditionAutoEquipDecks { get; }

	bool ConditionCheckIsBanned { get; }

	bool ConditionIsHaveGuild { get; }

	bool ConditionIsAvailableGuildWars { get; }

	ConfigEnums.GuildRoleAction ConditionGuildRole { get; }

	bool ConditionIsChampion { get; }

	bool ConditionIsCurrentWarChampion { get; }

	bool ConditionIsCheckAutoChampions { get; }

	TutorialStepCustomCondition CustomConditionType { get; }

	float ShowDelay { get; }

	RenderMode CanvasMode { get; }

	IReadOnlyList<IConfigTutorialItem> Items { get; }

	string InfoText { get; }

	Vector2 InfoPosition { get; }

	string TooltipText { get; }

	Vector2 TooltipPosition { get; }

	Vector3 ScaleOverride { get; }

	bool BattlePause { get; }

	float BattlePauseDelay { get; }

	IConfigTutorialCustomLogic CustomLogic { get; }

	bool PressToComplete { get; }

	TutorialPlace ConditionCompletePlace { get; }

	TutorialPhase ConditionCompletePhase { get; }

	IConfigTutorialStep ConditionNotSkipStep { get; }

	int SkipStep { get; }

	bool LongTapEnabled { get; }

	bool SkipInNoItems { get; }

	bool CompleteAllIfNotError { get; }

	bool ResetAll { get; }
}
