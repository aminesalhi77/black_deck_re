namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelTrait
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public int Level
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public int get_Level() { }

}

