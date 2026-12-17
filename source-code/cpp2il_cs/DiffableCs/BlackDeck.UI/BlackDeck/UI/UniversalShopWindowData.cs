namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class UniversalShopWindowData : WindowData
{
	[CompilerGenerated]
	[Nullable(2)]
	private readonly Func<DateTime> <GetRefreshTime>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <ShopId>k__BackingField; //Field offset: 0x18

	[Nullable(2)]
	public Func<DateTime> GetRefreshTime
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public string ShopId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UniversalShopWindowData(string shopId, Func<DateTime> getRefreshTime = null) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public Func<DateTime> get_GetRefreshTime() { }

	[CompilerGenerated]
	public string get_ShopId() { }

}

