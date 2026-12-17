namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public sealed class DataResultLiveOpsEndedPopup : BaseResult
{
	public IReadOnlyList<IDataModelItem> Rewards; //Field offset: 0x18
	public IReadOnlyList<IDataModelCard> Cards; //Field offset: 0x20

	public DataResultLiveOpsEndedPopup() { }

}

