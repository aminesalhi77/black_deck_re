namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelFragmentSummon
{

	public IReadOnlyDictionary<String, Int32> Limit
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Int32> Shards
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Int32> get_Limit() { }

	public IReadOnlyDictionary<String, Int32> get_Shards() { }

}

