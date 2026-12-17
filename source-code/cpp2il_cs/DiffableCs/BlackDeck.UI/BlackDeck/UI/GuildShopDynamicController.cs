namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class GuildShopDynamicController
{
	[CompilerGenerated]
	private IConfigGuildShopSlot <ConfigGuildShopSlot>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsSlotOpen>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <PurchaseCount>k__BackingField; //Field offset: 0x1C

	public private IConfigGuildShopSlot ConfigGuildShopSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private bool IsSlotOpen
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private int PurchaseCount
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public GuildShopDynamicController(IConfigGuildShopSlot configGuildShopSlot, bool isSlotOpen, int purchaseCount) { }

	[CompilerGenerated]
	public IConfigGuildShopSlot get_ConfigGuildShopSlot() { }

	[CompilerGenerated]
	public bool get_IsSlotOpen() { }

	[CompilerGenerated]
	public int get_PurchaseCount() { }

	[CompilerGenerated]
	private void set_ConfigGuildShopSlot(IConfigGuildShopSlot value) { }

	[CompilerGenerated]
	private void set_IsSlotOpen(bool value) { }

	[CompilerGenerated]
	private void set_PurchaseCount(int value) { }

	public void UpdatePurchaseCount(int purchaseCount) { }

}

