using System.Collections.Generic;

namespace BlackDeck;

public interface IDataSegmentConditionsGroup
{
	IReadOnlyList<IDataSegmentCondition> Conditionsions { get; }
}
