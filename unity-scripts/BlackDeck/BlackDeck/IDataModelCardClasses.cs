using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelCardClasses
{
	IReadOnlyList<IDataModelCardClass> CardClasses { get; }

	int GetCardClassLevel(ConfigEnums.CardClassType classType);
}
