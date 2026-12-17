namespace BlackDeck;

public interface IModuleUpdate : IModule
{
	void OnUpdate(float deltaTime);
}
