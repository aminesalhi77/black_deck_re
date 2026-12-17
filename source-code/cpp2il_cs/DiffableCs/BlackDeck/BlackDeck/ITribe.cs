namespace BlackDeck;

[NullableContext(1)]
public interface ITribe
{

	public string Icon
	{
		 get { } //Length: 0
	}

	public string Tag
	{
		 get { } //Length: 0
	}

	public int TribeId
	{
		 get { } //Length: 0
	}

	public string get_Icon() { }

	public string get_Tag() { }

	public int get_TribeId() { }

}

