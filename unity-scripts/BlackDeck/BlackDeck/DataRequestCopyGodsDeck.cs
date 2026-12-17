namespace BlackDeck;

public class DataRequestCopyGodsDeck : BaseRequest<DataRequestCopyGodsDeck, DataResultCopyGodsDeck>
{
	public string SourceDeck;

	public string TargetDeck;
}
