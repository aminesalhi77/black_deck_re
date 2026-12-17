namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class SetStatisticsValueRequest : BaseRequest<SetStatisticsValueRequest, SetStatisticsValueResult>
{
	public Dictionary<String, Int32> SetValues; //Field offset: 0x48
	public Dictionary<String, Int32> AddValues; //Field offset: 0x50

	public SetStatisticsValueRequest() { }

}

