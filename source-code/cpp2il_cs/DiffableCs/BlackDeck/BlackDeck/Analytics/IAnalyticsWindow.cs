namespace BlackDeck.Analytics;

[NullableContext(1)]
public interface IAnalyticsWindow
{

	public IReadOnlyDictionary<String, Object> ScreenShowAnalytics
	{
		 get { } //Length: 0
	}

	public IReadOnlyDictionary<String, Object> get_ScreenShowAnalytics() { }

}

