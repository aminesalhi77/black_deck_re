namespace BlackDeck;

[NullableContext(1)]
public interface ICreateResolverManager
{

	public IReadOnlyList<JsonConverter> GetConverters
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<JsonConverter> get_GetConverters() { }

}

