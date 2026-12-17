namespace BlackDeck;

[NullableContext(1)]
public interface IFeature
{

	public T GetFeatureConfigProvider() { }

	public void OnDispose() { }

	public void OnInitialized() { }

}

