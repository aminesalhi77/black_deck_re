namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureTutorial : IFeature
{

	public event Action<IFeatureTutorialStage> OnStageComplete
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<IFeatureTutorialStage> OnStageStart
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<IFeatureTutorialStep> OnStepStart
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsComplete
	{
		 get { } //Length: 0
	}

	public bool IsCompleteFirstStage
	{
		 get { } //Length: 0
	}

	public bool IsCompleteMain
	{
		 get { } //Length: 0
	}

	public bool IsCompleteSecondStage
	{
		 get { } //Length: 0
	}

	public OverrideCardItemId OverrideCardItemId
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnStageComplete(Action<IFeatureTutorialStage> value) { }

	[CompilerGenerated]
	public void add_OnStageStart(Action<IFeatureTutorialStage> value) { }

	[CompilerGenerated]
	public void add_OnStepStart(Action<IFeatureTutorialStep> value) { }

	public bool get_IsComplete() { }

	public bool get_IsCompleteFirstStage() { }

	public bool get_IsCompleteMain() { }

	public bool get_IsCompleteSecondStage() { }

	public OverrideCardItemId get_OverrideCardItemId() { }

	public IFeatureTutorialStage GetStageThatCanRun(TutorialPlace place, TutorialPhase phase, int turn = 0, int battleStage = -1, int rank = 0, string claimedMission = null) { }

	public void Initialize(IReadOnlyList<IConfigTutorialStage> stages) { }

	public bool IsCompleteStage(string stageName) { }

	public bool IsNeedReturnToMainMenu() { }

	public UniTask OnClickBackground(CancellationToken token) { }

	public UniTask OnClickItem(string id, CancellationToken token) { }

	[CompilerGenerated]
	public void remove_OnStageComplete(Action<IFeatureTutorialStage> value) { }

	[CompilerGenerated]
	public void remove_OnStageStart(Action<IFeatureTutorialStage> value) { }

	[CompilerGenerated]
	public void remove_OnStepStart(Action<IFeatureTutorialStep> value) { }

	public void SetCompleteStage(string stageId) { }

	[NullableContext(2)]
	public IFeatureTutorialStage StageActive() { }

	public void StageCancel() { }

	public void StageComplete() { }

	public IFeatureTutorialStage StageTrigger(TutorialPlace place, TutorialPhase phase, int turn = 0, int battleStage = -1, int rank = 0, string claimedMission = null) { }

}

