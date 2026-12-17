namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class LocalizationData : ILocalizationData
{
	[SerializeField]
	private string id; //Field offset: 0x10
	[SerializeField]
	[Space]
	private List<LocalizationLanguageData> languagesData; //Field offset: 0x18

	public override string ID
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<ILocalizationLanguageData> LanguagesData
	{
		 get { } //Length: 8
	}

	public LocalizationData() { }

	public override string get_ID() { }

	public override IReadOnlyList<ILocalizationLanguageData> get_LanguagesData() { }

}

