namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGodsSummonDropType
{

	public int DropWeight
	{
		 get { } //Length: 0
	}

	public int TopX
	{
		 get { } //Length: 0
	}

	public CardTypes Type
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigGodsSummonWeight> Weights
	{
		 get { } //Length: 0
	}

	public int get_DropWeight() { }

	public int get_TopX() { }

	public CardTypes get_Type() { }

	public IReadOnlyList<IConfigGodsSummonWeight> get_Weights() { }

}

