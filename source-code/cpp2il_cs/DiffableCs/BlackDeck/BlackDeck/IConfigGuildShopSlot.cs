namespace BlackDeck;

[NullableContext(1)]
public interface IConfigGuildShopSlot
{

	public int FreeSlotCooldown
	{
		 get { } //Length: 0
	}

	public Color GlowColor
	{
		 get { } //Length: 0
	}

	public int GuildLevel
	{
		 get { } //Length: 0
	}

	public bool IsFree
	{
		 get { } //Length: 0
	}

	public bool IsHighlight
	{
		 get { } //Length: 0
	}

	public int Limit
	{
		 get { } //Length: 0
	}

	public IDataLootConfig LootConfig
	{
		 get { } //Length: 0
	}

	public ResourceType PayResourceType
	{
		 get { } //Length: 0
	}

	public int PositionOrder
	{
		 get { } //Length: 0
	}

	public int Price
	{
		 get { } //Length: 0
	}

	public string SlotId
	{
		 get { } //Length: 0
	}

	public int get_FreeSlotCooldown() { }

	public Color get_GlowColor() { }

	public int get_GuildLevel() { }

	public bool get_IsFree() { }

	public bool get_IsHighlight() { }

	public int get_Limit() { }

	public IDataLootConfig get_LootConfig() { }

	public ResourceType get_PayResourceType() { }

	public int get_PositionOrder() { }

	public int get_Price() { }

	public string get_SlotId() { }

}

