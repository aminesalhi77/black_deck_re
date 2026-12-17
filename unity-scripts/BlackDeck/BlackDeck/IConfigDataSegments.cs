using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigDataSegments
{
	IReadOnlyList<IDataSegment> Segments { get; }
}
