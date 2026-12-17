namespace BlackDeck;

[NullableContext(1)]
public interface ILocalizationData
{

	public string ID
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ILocalizationLanguageData> LanguagesData
	{
		 get { } //Length: 0
	}

	public string get_ID() { }

	public IReadOnlyList<ILocalizationLanguageData> get_LanguagesData() { }

}

