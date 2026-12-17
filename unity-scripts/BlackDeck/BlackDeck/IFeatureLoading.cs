namespace BlackDeck;

public interface IFeatureLoading : IFeature, ILoading
{
	bool IsLoadingComplete { get; }
}
