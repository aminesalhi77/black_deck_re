namespace BlackDeck;

[NullableContext(1)]
public interface IBundle
{

	public int AbGroup
	{
		 get { } //Length: 0
	}

	public string Hash
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public int Size
	{
		 get { } //Length: 0
	}

	public int get_AbGroup() { }

	public string get_Hash() { }

	public string get_Name() { }

	public int get_Size() { }

}

