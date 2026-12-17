namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureTutorialStep
{

	public IConfigTutorialStep Config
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

	public IConfigTutorialStep get_Config() { }

	public bool get_IsComplete() { }

	public bool get_IsRunning() { }

	public UniTask Wait(CancellationToken token) { }

}

