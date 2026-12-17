using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureTutorial : IFeature
{
	bool IsComplete { get; }

	bool IsCompleteMain { get; }

	bool IsCompleteFirstStage { get; }

	bool IsCompleteSecondStage { get; }

	ConfigEnums.OverrideCardItemId OverrideCardItemId { get; }

	event Action<IFeatureTutorialStage> OnStageStart;

	event Action<IFeatureTutorialStep> OnStepStart;

	event Action<IFeatureTutorialStage> OnStageComplete;

	void Initialize(IReadOnlyList<IConfigTutorialStage> stages);

	bool IsCompleteStage(string stageName);

	IFeatureTutorialStage GetStageThatCanRun(TutorialPlace place, TutorialPhase phase, int turn = 0, int battleStage = -1, int rank = 0, string claimedMission = null);

	IFeatureTutorialStage StageTrigger(TutorialPlace place, TutorialPhase phase, int turn = 0, int battleStage = -1, int rank = 0, string claimedMission = null);

	IFeatureTutorialStage? StageActive();

	void StageCancel();

	void StageComplete();

	UniTask OnClickBackground(CancellationToken token);

	UniTask OnClickItem(string id, CancellationToken token);

	bool IsNeedReturnToMainMenu();

	void SetCompleteStage(string stageId);
}
