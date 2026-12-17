namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class LocalizationLanguageData : ILocalizationLanguageData
{
	[SerializeField]
	private string language; //Field offset: 0x10
	[SerializeField]
	[TextArea(1, 1000)]
	private string translation; //Field offset: 0x18
	[SerializeField]
	private bool isRichText; //Field offset: 0x20

	public override string Language
	{
		 get { } //Length: 8
	}

	public override string Translation
	{
		 get { } //Length: 8
	}

	public LocalizationLanguageData() { }

	public override string get_Language() { }

	public override string get_Translation() { }

}

