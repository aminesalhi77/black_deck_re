namespace BlackDeck;

public class PurchaseResult
{
	public bool IsSuccess; //Field offset: 0x10
	[Nullable(1)]
	public IReadOnlyList<IDataModelItem> Rewards; //Field offset: 0x18

	public PurchaseResult() { }

}

