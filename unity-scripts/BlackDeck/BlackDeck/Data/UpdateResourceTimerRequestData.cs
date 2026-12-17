using System;

namespace BlackDeck.Data;

public struct UpdateResourceTimerRequestData
{
	public DateTime timerValue;

	public ConfigEnums.ResourceType resourceType;

	public int addValue;
}
