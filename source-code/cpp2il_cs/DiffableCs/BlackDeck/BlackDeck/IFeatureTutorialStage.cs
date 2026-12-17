namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureTutorialStage
{

	public IConfigTutorialStage Config
	{
		 get { } //Length: 0
	}

	public bool IsComplete
	{
		 get { } //Length: 0
	}

	public bool IsRunning
	{
		 get { } //Length: 0
	}

	public bool IsStarted
	{
		 get { } //Length: 0
	}

	public IFeatureTutorialStep StepActive
	{
		 get { } //Length: 0
	}

	public void Complete() { }

	public IConfigTutorialStage get_Config() { }

	public bool get_IsComplete() { }

	public bool get_IsRunning() { }

	public bool get_IsStarted() { }

	public IFeatureTutorialStep get_StepActive() { }

	public void Reset() { }

	public UniTask Wait(CancellationToken token) { }

}

