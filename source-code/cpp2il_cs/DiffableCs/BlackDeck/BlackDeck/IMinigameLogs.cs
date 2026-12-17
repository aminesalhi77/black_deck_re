namespace BlackDeck;

[NullableContext(1)]
public interface IMinigameLogs
{

	public MiniGameMode GameMode
	{
		 get { } //Length: 0
	}

	public int StepCounter
	{
		 get { } //Length: 0
	}

	public JObject CreateLogObject() { }

	public MiniGameMode get_GameMode() { }

	public int get_StepCounter() { }

}

