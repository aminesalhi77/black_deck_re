namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public class DataFeatureRank : DataFeatureBase
{

	public DataFeatureRank() { }

	public IReadOnlyList<IRankLock> GetLocks(bool isVisible, int rank, int stage) { }

	public bool IsLock(LockFeature feature, bool isVisible, out IRankLock lockConfig) { }

}

