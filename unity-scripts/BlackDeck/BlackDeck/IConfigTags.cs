using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigTags
{
	IReadOnlyList<string> CardTags { get; }
}
