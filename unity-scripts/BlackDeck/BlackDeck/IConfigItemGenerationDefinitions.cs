using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigItemGenerationDefinitions
{
	IReadOnlyList<IConfigItemGenerationDefinition> ItemGenerationDefinitionConfig { get; }

	IConfigItemGenerationDefinition Get(string id);
}
