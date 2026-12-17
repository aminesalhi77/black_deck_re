using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IDataModelTimers
{
	DateTime GetTimer(TimersType value);

	void SetTimer(TimersType key, DateTime value);

	DateTime GetResource(ConfigEnums.ResourceType value);

	DateTime GetTempResource(ConfigEnums.ResourceType key);

	IEnumerable<ResourceTimerData> GetAllResourceTimers();
}
