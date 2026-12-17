namespace BlackDeck;

public interface IFeature
{
	void OnInitialized();

	void OnDispose();

	T GetFeatureConfigProvider<T>() where T : class;
}
