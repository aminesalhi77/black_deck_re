namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class DataRequestGuildShopUpdate : BaseRequest<DataRequestGuildShopUpdate, DataResultGuildShopUpdate>
{
	[CompilerGenerated]
	private readonly int <ReadyTimerSlots>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly bool <IsRefreshLimits>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly bool <IsDisableAlert>k__BackingField; //Field offset: 0x4D

	public bool IsDisableAlert
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsRefreshLimits
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int ReadyTimerSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DataRequestGuildShopUpdate(bool isDisableAlert, int readyTimerSlots = -1, bool isRefreshLimits = false) { }

	[CompilerGenerated]
	public bool get_IsDisableAlert() { }

	[CompilerGenerated]
	public bool get_IsRefreshLimits() { }

	[CompilerGenerated]
	public int get_ReadyTimerSlots() { }

}

