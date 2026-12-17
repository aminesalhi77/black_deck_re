namespace BlackDeck;

public interface IFeatureDeepLink : IFeature
{

	public void ProcessDeepLink() { }

	[NullableContext(1)]
	public void ProcessDeepLink(string deepLink) { }

}

