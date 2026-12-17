namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuildShop", menuName = "ScriptableObject/Guilds/ConfigGuildShop", order = 103)]
[Nullable(0)]
[NullableContext(1)]
public class ConfigGuildShop : BaseConfig, IConfigGuildShop, IAutoConfigurable
{
	[SerializeField]
	internal List<ConfigGuildShopSlot> shopSlots; //Field offset: 0x18
	private Dictionary<Int32, List`1<IConfigGuildShopSlot>> _shopBySlotCache; //Field offset: 0x20

	public override IReadOnlyList<IConfigGuildShopSlot> ShopSlots
	{
		 get { } //Length: 8
	}

	public ConfigGuildShop() { }

	public override IReadOnlyList<IConfigGuildShopSlot> get_ShopSlots() { }

	public override int GetShopSlotsCountByLevel(int guildLevel) { }

	public override void UpdateConfig(bool strict) { }

}

