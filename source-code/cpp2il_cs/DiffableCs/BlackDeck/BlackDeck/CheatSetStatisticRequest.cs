namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CheatSetStatisticRequest : BaseRequest<CheatSetStatisticRequest, CheatSetStatisticResult>
{
	public string StatisticKey; //Field offset: 0x48
	public int Value; //Field offset: 0x50

	[JsonConstructor]
	public CheatSetStatisticRequest() { }

	public CheatSetStatisticRequest(string statisticKey, int value) { }

}

