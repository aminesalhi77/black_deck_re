namespace BlackDeck;

[NullableContext(1)]
public interface IConfigItemGenerationDefinitions
{

	public IReadOnlyList<IConfigItemGenerationDefinition> ItemGenerationDefinitionConfig
	{
		 get { } //Length: 0
	}

	public IConfigItemGenerationDefinition Get(string id) { }

	public IReadOnlyList<IConfigItemGenerationDefinition> get_ItemGenerationDefinitionConfig() { }

}

