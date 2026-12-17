using System;

namespace BlackDeck;

public interface IEventTime
{
	DateTime timeEnd { get; set; }

	DateTime timeStart { get; set; }

	TimeSpan timeDiff { get; set; }

	double TimeToEndSeconds();
}
