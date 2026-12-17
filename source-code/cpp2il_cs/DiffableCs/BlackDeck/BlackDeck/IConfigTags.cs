namespace BlackDeck;

[NullableContext(1)]
public interface IConfigTags
{

	public IReadOnlyList<String> CardTags
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<String> get_CardTags() { }

}

