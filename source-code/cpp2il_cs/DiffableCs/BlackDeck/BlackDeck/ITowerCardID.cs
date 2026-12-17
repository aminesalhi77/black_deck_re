namespace BlackDeck;

[NullableContext(1)]
public interface ITowerCardID
{

	public int CagedLevel
	{
		 get { } //Length: 0
	}

	public string CardID
	{
		 get { } //Length: 0
	}

	public int Level
	{
		 get { } //Length: 0
	}

	public int get_CagedLevel() { }

	public string get_CardID() { }

	public int get_Level() { }

	public void SetCagedLevel(int cagedLevel) { }

	public void SetLevel(int level) { }

}

