namespace BlackDeck.Data;

public class DataEventSummonLiveOpsChanged : IDataEventSummonLiveOpsChanged, IDataEventBase, IEventBase
{
	[CompilerGenerated]
	[Nullable(1)]
	private readonly List<ISummonLiveOpsAnalytics> <Analytics>k__BackingField; //Field offset: 0x10

	[Nullable(1)]
	public override List<ISummonLiveOpsAnalytics> Analytics
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public DataEventSummonLiveOpsChanged(List<ISummonLiveOpsAnalytics> analytics) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override List<ISummonLiveOpsAnalytics> get_Analytics() { }

}

