namespace BlackDeck;

[NullableContext(1)]
public interface IWeight
{

	public string Type
	{
		 get { } //Length: 0
	}

	public int Value
	{
		 get { } //Length: 0
	}

	public string get_Type() { }

	public int get_Value() { }

}

