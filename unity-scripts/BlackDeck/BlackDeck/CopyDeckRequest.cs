namespace BlackDeck;

public class CopyDeckRequest : BaseRequest<CopyDeckRequest, CopyDeckRequestResult>
{
	public string SourceDeck;

	public string TargetDeck;
}
