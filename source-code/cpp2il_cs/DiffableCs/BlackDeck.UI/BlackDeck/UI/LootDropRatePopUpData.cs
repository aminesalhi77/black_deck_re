namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LootDropRatePopUpData : WindowData
{
	[CompilerGenerated]
	private readonly string <ShopPackId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Action <OnBuy>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Action<RectTransform> <OnAd>k__BackingField; //Field offset: 0x20

	public Action<RectTransform> OnAd
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Action OnBuy
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string ShopPackId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LootDropRatePopUpData(string shopPackId, Action onBuy, Action<RectTransform> onAd) { }

	[CompilerGenerated]
	public Action<RectTransform> get_OnAd() { }

	[CompilerGenerated]
	public Action get_OnBuy() { }

	[CompilerGenerated]
	public string get_ShopPackId() { }

}

