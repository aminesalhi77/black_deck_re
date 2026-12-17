namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildShopSlot : IConfigGuildShopSlot, ISerializationCallbackReceiver
{
	[FromCsv("SlotID")]
	[SerializeField]
	internal string slotId; //Field offset: 0x10
	[FromCsv("GuildLevelOpen")]
	[SerializeField]
	internal int guildLevel; //Field offset: 0x18
	[FromCsv("Limit")]
	[SerializeField]
	internal int limit; //Field offset: 0x1C
	[FromCsv("Price")]
	[SerializeField]
	internal int price; //Field offset: 0x20
	[FromCsv("PayResourceType")]
	[SerializeField]
	internal ResourceType payResourceType; //Field offset: 0x24
	[FromCsv("IsFree")]
	[SerializeField]
	internal bool isFree; //Field offset: 0x28
	[FromCsv("FreeSlotCooldown")]
	[SerializeField]
	internal int freeSlotCooldown; //Field offset: 0x2C
	[FromCsv("GlowColor")]
	[SerializeField]
	[Space]
	internal Color glowColor; //Field offset: 0x30
	[FromCsv("IsHighlight")]
	[SerializeField]
	internal int isHighlight; //Field offset: 0x40
	[FromCsv("PositionOrder")]
	[SerializeField]
	internal int positionOrder; //Field offset: 0x44
	[SerializeField]
	[Space]
	internal DataLootConfig lootConfig; //Field offset: 0x48
	private ObscuredInt _obscuredLimit; //Field offset: 0x50
	private ObscuredInt _obscuredPrice; //Field offset: 0x64
	private ObscuredInt _obscuredPayResourceType; //Field offset: 0x78

	public override int FreeSlotCooldown
	{
		 get { } //Length: 8
	}

	public override Color GlowColor
	{
		 get { } //Length: 12
	}

	public override int GuildLevel
	{
		 get { } //Length: 8
	}

	public override bool IsFree
	{
		 get { } //Length: 8
	}

	public override bool IsHighlight
	{
		 get { } //Length: 16
	}

	public override int Limit
	{
		 get { } //Length: 48
	}

	public override IDataLootConfig LootConfig
	{
		 get { } //Length: 8
	}

	public override ResourceType PayResourceType
	{
		 get { } //Length: 48
	}

	public override int PositionOrder
	{
		 get { } //Length: 8
	}

	public override int Price
	{
		 get { } //Length: 48
	}

	public override string SlotId
	{
		 get { } //Length: 8
	}

	public ConfigGuildShopSlot(DataLootConfig lootConfig) { }

	public override int get_FreeSlotCooldown() { }

	public override Color get_GlowColor() { }

	public override int get_GuildLevel() { }

	public override bool get_IsFree() { }

	public override bool get_IsHighlight() { }

	public override int get_Limit() { }

	public override IDataLootConfig get_LootConfig() { }

	public override ResourceType get_PayResourceType() { }

	public override int get_PositionOrder() { }

	public override int get_Price() { }

	public override string get_SlotId() { }

	public bool IsValid() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

