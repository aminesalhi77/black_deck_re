namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class GuildShopItemWindowData : WindowData
{
	[CompilerGenerated]
	private readonly IConfigGuildShopSlot <ConfigGuildShopSlot>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IDataModelItem <LootItem>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <IsLevelLocked>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsLimitLocked>k__BackingField; //Field offset: 0x21

	public IConfigGuildShopSlot ConfigGuildShopSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsLevelLocked
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsLimitLocked
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IDataModelItem LootItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GuildShopItemWindowData(IConfigGuildShopSlot configGuildShopSlot, IDataModelItem lootItem, bool isLevelLocked, bool isLimitLocked) { }

	[CompilerGenerated]
	public IConfigGuildShopSlot get_ConfigGuildShopSlot() { }

	[CompilerGenerated]
	public bool get_IsLevelLocked() { }

	[CompilerGenerated]
	public bool get_IsLimitLocked() { }

	[CompilerGenerated]
	public IDataModelItem get_LootItem() { }

}

