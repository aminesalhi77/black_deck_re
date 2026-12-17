namespace BlackDeck;

public interface IFeatureDeepLink : IFeature
{
	void ProcessDeepLink();

	void ProcessDeepLink(string deepLink);
}
