namespace BlackDeck;

[NullableContext(1)]
public interface ILocalizationSheet
{

	public IReadOnlyList<ILocalizationData> LocalizationData
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<ILocalizationData> get_LocalizationData() { }

}

