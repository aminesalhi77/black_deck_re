namespace BlackDeck;

[NullableContext(1)]
public interface ILoading
{

	public IReadOnlyList<ILoadingTask> Tasks
	{
		 get { } //Length: 0
	}

	public UniTask CopyFromPlayFab(NetworkContext playFabContext, NetworkContext nakamaContext, CancellationToken cancellationToken) { }

	public IReadOnlyList<ILoadingTask> get_Tasks() { }

	public UniTask PartialLoad(Dictionary<String, String> remoteData, CancellationToken token) { }

}

