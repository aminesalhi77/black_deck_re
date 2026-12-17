using System;

namespace BlackDeck;

public interface IDataSummonEventProgress
{
	string ID { get; }

	DateTime EndTime { get; }

	bool IsActive { get; }

	void SetEndTime(DateTime value);

	void SetState(bool value);
}
