namespace BlackDeck;

[NullableContext(1)]
public interface IConfigTutorialBase
{

	public string Id
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
	}

	public string get_Id() { }

	public string get_Name() { }

	public void Init() { }

}

