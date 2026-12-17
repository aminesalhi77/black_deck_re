namespace BlackDeck;

public sealed class DataRequestUpgradeCardLevelCap : BaseRequest<DataRequestUpgradeCardLevelCap, DataResultUpgradeCardLevelCap>, IHasSourceData
{
	public SourceData Source { get; }

	public DataRequestUpgradeCardLevelCap(SourceData source)
	{
	}
}
