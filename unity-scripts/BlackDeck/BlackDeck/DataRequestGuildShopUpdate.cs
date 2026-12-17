namespace BlackDeck;

public sealed class DataRequestGuildShopUpdate : BaseRequest<DataRequestGuildShopUpdate, DataResultGuildShopUpdate>
{
	public int ReadyTimerSlots { get; }

	public bool IsRefreshLimits { get; }

	public bool IsDisableAlert { get; }

	public DataRequestGuildShopUpdate(bool isDisableAlert, int readyTimerSlots = -1, bool isRefreshLimits = false)
	{
	}
}
