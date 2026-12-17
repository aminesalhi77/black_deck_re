namespace BlackDeck;

public interface IModuleOnApplicationResume : IModule
{

	public UniTask OnApplicationResume(CancellationToken token) { }

}

