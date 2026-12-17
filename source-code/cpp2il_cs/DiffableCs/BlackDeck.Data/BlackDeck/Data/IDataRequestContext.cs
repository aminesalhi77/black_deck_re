namespace BlackDeck.Data;

public interface IDataRequestContext : IDataContext
{

	[NullableContext(1)]
	public UniTask ProcessHandler(T request, IDataRequest parent, CancellationToken token) { }

}

