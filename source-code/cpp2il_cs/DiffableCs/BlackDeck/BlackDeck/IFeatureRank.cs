namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureRank : IFeature
{

	public IReadOnlyList<IRankLock> GetLocks(bool isVisible, int rank, int stage) { }

	public bool IsLock(LockFeature feature, bool isVisible, out IRankLock lockConfig) { }

}

