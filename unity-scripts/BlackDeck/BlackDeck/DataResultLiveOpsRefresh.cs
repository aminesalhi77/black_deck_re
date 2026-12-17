namespace BlackDeck;

public sealed class DataResultLiveOpsRefresh : BaseResult, IConditionallyRefresh
{
	public bool IsRefresh { get; set; }
}
