using System.Collections.Generic;

namespace BlackDeck.Analytics;

public interface IAnalyticsWindow
{
	IReadOnlyDictionary<string, object> ScreenShowAnalytics { get; }
}
