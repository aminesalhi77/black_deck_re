namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureFuse : DataFeatureBase
{

	public DataFeatureFuse() { }

	public IReadOnlyList<IConfigFuseCard> GetAllMainFuses() { }

	private IReadOnlyList<IConfigFuseCard> GetFusesWithLimit(IEnumerable<IConfigFuseCard> fuses) { }

	public IReadOnlyList<IConfigFuseCard> GetSubFuses(string id) { }

	public bool IsLimitedTimeEvent(string mainFuseId) { }

	public bool IsLimitedTimeEvent(IConfigFuseCard fuseConfig) { }

}

