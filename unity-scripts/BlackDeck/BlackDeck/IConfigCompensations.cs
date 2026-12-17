using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigCompensations
{
	IReadOnlyList<IConfigCompensation> Compensations { get; }
}
