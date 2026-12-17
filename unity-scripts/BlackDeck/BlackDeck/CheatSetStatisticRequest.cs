using Newtonsoft.Json;

namespace BlackDeck;

public class CheatSetStatisticRequest : BaseRequest<CheatSetStatisticRequest, CheatSetStatisticResult>
{
	public string StatisticKey;

	public int Value;

	[JsonConstructor]
	public CheatSetStatisticRequest()
	{
	}

	public CheatSetStatisticRequest(string statisticKey, int value)
	{
	}
}
