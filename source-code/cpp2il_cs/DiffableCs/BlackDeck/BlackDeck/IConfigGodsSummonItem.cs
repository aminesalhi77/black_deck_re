namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGodsSummonItem
{

	public int DropWeight
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigGodsSummonWeight> Weights
	{
		 get { } //Length: 0
	}

	public int get_DropWeight() { }

	public string get_Id() { }

	public IReadOnlyList<IConfigGodsSummonWeight> get_Weights() { }

}

