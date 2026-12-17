namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class DataLiveOpsRequestResult : BaseResult
{
	public Dictionary<String, Int32> Groups; //Field offset: 0x18
	public Dictionary<String, List`1<ILiveOpsEntity>> EntriesByEventId; //Field offset: 0x20

	public DataLiveOpsRequestResult() { }

}

