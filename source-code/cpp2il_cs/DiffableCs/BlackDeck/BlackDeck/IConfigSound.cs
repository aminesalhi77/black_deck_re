namespace BlackDeck;

[NullableContext(1)]
public interface IConfigSound
{

	public IReadOnlyList<AudioClip> ClipsList
	{
		 get { } //Length: 0
	}

	public float SpamDelay
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<AudioClip> get_ClipsList() { }

	public float get_SpamDelay() { }

}

