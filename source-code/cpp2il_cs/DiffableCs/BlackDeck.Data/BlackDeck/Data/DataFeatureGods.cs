namespace BlackDeck.Data;

public class DataFeatureGods : DataFeatureBase
{

	public DataFeatureGods() { }

	[NullableContext(1)]
	public IConfigCard GetCardConfigFromShardId(string shardId, bool isGod) { }

}

