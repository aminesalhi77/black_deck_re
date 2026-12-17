using System.Collections.Generic;

namespace BlackDeck;

public class SetStatisticsValueRequest : BaseRequest<SetStatisticsValueRequest, SetStatisticsValueResult>
{
	public Dictionary<string, int> SetValues;

	public Dictionary<string, int> AddValues;
}
