using System;

namespace BlackDeck.Data;

public interface IGameTime
{
	DateTime Now { get; }

	DateTime GetServerTime(TimeSpan withShift);

	DateTime GetServerTime(IDataPlayer player);

	DateTime GetUtcTime(IDataPlayer player);

	DateTime Add(TimeSpan fromDays);
}
