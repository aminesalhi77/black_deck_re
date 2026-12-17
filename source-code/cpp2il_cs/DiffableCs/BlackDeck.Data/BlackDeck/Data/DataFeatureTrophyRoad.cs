namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureTrophyRoad : DataFeatureBase
{
	private readonly Dictionary<String, IConfigLiveOpsEvent> _progressCurrencyToConfigMap; //Field offset: 0x20

	public Dictionary<String, IConfigLiveOpsEvent> ProgressCurrencyToConfigMap
	{
		 get { } //Length: 8
	}

	public DataFeatureTrophyRoad() { }

	public Dictionary<String, IConfigLiveOpsEvent> get_ProgressCurrencyToConfigMap() { }

	public string GetTrophyRoadBySoftCurrency(string softCurrencyId) { }

}

