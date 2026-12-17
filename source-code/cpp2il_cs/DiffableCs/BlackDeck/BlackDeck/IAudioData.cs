namespace BlackDeck;

[NullableContext(1)]
public interface IAudioData
{

	public string AudioName
	{
		 get { } //Length: 0
	}

	public float Timer
	{
		 get { } //Length: 0
	}

	public string get_AudioName() { }

	public float get_Timer() { }

}

