namespace BlackDeck.Data;

[NullableContext(1)]
public interface IDataRequestHandler
{

	public UniTask<Boolean> HandleRequest(IDataRequest request, IDataRequestContext context, CancellationToken token) { }

}

