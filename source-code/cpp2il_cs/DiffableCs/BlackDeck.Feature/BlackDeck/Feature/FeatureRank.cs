namespace BlackDeck.Feature;

public class FeatureRank : FeatureBase, IFeatureRank, IFeature
{
	[Nullable(1)]
	private DataFeatureRank _dataFeatureRank; //Field offset: 0x10

	public FeatureRank() { }

	[NullableContext(1)]
	public override IReadOnlyList<IRankLock> GetLocks(bool isVisible, int rank, int stage) { }

	[NullableContext(1)]
	public override bool IsLock(LockFeature feature, bool isVisible, out IRankLock lockConfig) { }

	public virtual void OnInitialized() { }

}

