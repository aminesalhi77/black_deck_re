namespace BlackDeck;

[NullableContext(1)]
public interface ILevelExpList
{

	public IReadOnlyList<Int32> Values
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<Int32> get_Values() { }

}

