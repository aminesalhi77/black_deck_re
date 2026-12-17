namespace BlackDeck;

public interface IAvatarConfig
{

	public int Id
	{
		 get { } //Length: 0
	}

	public DateTime UnlockTime
	{
		 get { } //Length: 0
	}

	public int get_Id() { }

	public DateTime get_UnlockTime() { }

	public bool IsAvailable(DateTime current) { }

}

