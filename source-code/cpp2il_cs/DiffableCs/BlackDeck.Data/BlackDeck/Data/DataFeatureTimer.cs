namespace BlackDeck.Data;

public class DataFeatureTimer : DataFeatureBase
{

	public DataFeatureTimer() { }

	public TimeSpan GetPassedTime(DateTime dataTime) { }

	public DateTime GetServerTime() { }

	public DateTime GetTime() { }

	[NullableContext(1)]
	public DateTime GetTime(IDataPlayer dataPlayer) { }

	public DateTime GetUtcTime() { }

}

