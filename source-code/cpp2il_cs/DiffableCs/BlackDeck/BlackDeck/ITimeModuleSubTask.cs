namespace BlackDeck;

public interface ITimeModuleSubTask
{

	public UniTask Execute(DateTime timeUtc, CancellationToken cancellationToken) { }

}

