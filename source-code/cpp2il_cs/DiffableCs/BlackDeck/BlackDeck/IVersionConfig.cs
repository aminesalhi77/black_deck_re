namespace BlackDeck;

[NullableContext(1)]
public interface IVersionConfig
{

	public string AppVersion
	{
		 get { } //Length: 0
	}

	public string ConfigVersion
	{
		 get { } //Length: 0
	}

	public string get_AppVersion() { }

	public string get_ConfigVersion() { }

}

