using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGuildShopSlot : IConfigGuildShopSlot, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("SlotID")]
	internal string slotId;

	[SerializeField]
	[FromCsv("GuildLevelOpen")]
	internal int guildLevel;

	[SerializeField]
	[FromCsv("Limit")]
	internal int limit;

	[SerializeField]
	[FromCsv("Price")]
	internal int price;

	[SerializeField]
	[FromCsv("PayResourceType")]
	internal ConfigEnums.ResourceType payResourceType;

	[SerializeField]
	[FromCsv("IsFree")]
	internal bool isFree;

	[SerializeField]
	[FromCsv("FreeSlotCooldown")]
	internal int freeSlotCooldown;

	[FromCsv("GlowColor")]
	[SerializeField]
	[Space]
	internal Color glowColor;

	[SerializeField]
	[FromCsv("IsHighlight")]
	internal int isHighlight;

	[FromCsv("PositionOrder")]
	[SerializeField]
	internal int positionOrder;

	[SerializeField]
	[Space]
	internal DataLootConfig lootConfig;

	private ObscuredInt _obscuredLimit;

	private ObscuredInt _obscuredPrice;

	private ObscuredInt _obscuredPayResourceType;

	public string SlotId => null;

	public int GuildLevel => 0;

	public int Limit => 0;

	public int Price => 0;

	public ConfigEnums.ResourceType PayResourceType => ConfigEnums.ResourceType.Experience;

	public bool IsFree => false;

	public int FreeSlotCooldown => 0;

	public IDataLootConfig LootConfig => null;

	public Color GlowColor => default;

	public bool IsHighlight => false;

	public int PositionOrder => 0;

	public ConfigGuildShopSlot(DataLootConfig lootConfig)
	{
	}

	public bool IsValid()
	{
		return false;
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
