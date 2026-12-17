namespace BlackDeck;

public sealed class RefreshFoundCardsRequestResult : BaseResult, IConditionallyRefresh
{
	public bool IsRefresh { get; set; }
}
