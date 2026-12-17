namespace BlackDeck;

public interface IFeatureUpdate : IFeature
{
	void OnUpdate(float deltaTime);
}
