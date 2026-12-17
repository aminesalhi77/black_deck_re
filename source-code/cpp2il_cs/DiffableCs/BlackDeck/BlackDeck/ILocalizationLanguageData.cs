namespace BlackDeck;

[NullableContext(1)]
public interface ILocalizationLanguageData
{

	public string Language
	{
		 get { } //Length: 0
	}

	public string Translation
	{
		 get { } //Length: 0
	}

	public string get_Language() { }

	public string get_Translation() { }

}

