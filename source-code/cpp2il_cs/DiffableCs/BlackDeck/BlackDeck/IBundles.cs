namespace BlackDeck;

[NullableContext(1)]
public interface IBundles
{

	public IReadOnlyList<IBundle> Bundle
	{
		 get { } //Length: 0
	}

	public string Id
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> RemoveBundle
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IBundle> get_Bundle() { }

	public string get_Id() { }

	public IReadOnlyList<String> get_RemoveBundle() { }

}

