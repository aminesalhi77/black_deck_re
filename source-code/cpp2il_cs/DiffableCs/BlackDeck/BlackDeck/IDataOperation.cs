namespace BlackDeck;

[NullableContext(1)]
public interface IDataOperation
{

	public string Id
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Int64> Values
	{
		 get { } //Length: 0
	}

	public string get_Id() { }

	public IReadOnlyDictionary<String, Int64> get_Values() { }

}

