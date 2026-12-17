using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "ConfigGuildShop", menuName = "ScriptableObject/Guilds/ConfigGuildShop", order = 103)]
public class ConfigGuildShop : BaseConfig, IConfigGuildShop, IAutoConfigurable
{
	[SerializeField]
	internal List<ConfigGuildShopSlot> shopSlots;

	private Dictionary<int, List<IConfigGuildShopSlot>> _shopBySlotCache;

	public IReadOnlyList<IConfigGuildShopSlot> ShopSlots => null;

	public int GetShopSlotsCountByLevel(int guildLevel)
	{
		return 0;
	}

	public void UpdateConfig(bool strict)
	{
	}
}
