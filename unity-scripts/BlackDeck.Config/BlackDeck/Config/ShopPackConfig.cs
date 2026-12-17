using System;
using System.Collections.Generic;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ShopPackConfig : IConfigShopPack, IShopItemConfig, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("%PackID")]
	internal string id;

	[SerializeField]
	[FromCsv("Tab")]
	internal ConfigEnums.ShopTabs tab;

	[SerializeField]
	[FromCsv("Category")]
	internal string category;

	[SerializeField]
	[FromCsv("MinRank")]
	internal int openRank;

	[SerializeField]
	[FromCsv("StockLimitType")]
	internal ConfigEnums.ShopStockLimitType stockLimitType;

	[FromCsv("Stock")]
	[SerializeField]
	internal int stock;

	[SerializeField]
	[FromCsv("Cooldown")]
	internal int cooldown;

	[SerializeField]
	[FromCsv("ProductId")]
	internal string productId;

	[SerializeField]
	[FromCsv("ResourceType")]
	internal ConfigEnums.ResourceType resourceType;

	[SerializeField]
	[FromCsv("SoftCurrency")]
	internal string softCurrency;

	[FromCsv("Price")]
	[SerializeField]
	internal int price;

	[SerializeField]
	[FromCsv("Tag")]
	internal string tag;

	[SerializeField]
	[FromCsv("Profit")]
	internal int profit;

	[FromCsv("LootPackage")]
	[SerializeField]
	internal string lootPackageId;

	[SerializeField]
	internal ConfigStatisticCondition[] conditions;

	[SerializeField]
	private string conditionsRaw;

	[SerializeField]
	internal int discount;

	[SerializeField]
	internal string tagSprite;

	[SerializeField]
	[HideInInspector]
	internal string[]? itemGroupRaw;

	[SerializeField]
	private GameItemGroup gameItemGroup;

	private ObscuredInt _obscuredStockLimitType;

	private ObscuredInt _obscuredStock;

	private ObscuredInt _obscuredCooldown;

	private ObscuredInt _obscuredPrice;

	private ObscuredInt _obscuredResourceType;

	public string Id => null;

	ConfigEnums.ShopTabs IConfigShopPack.Tab => ConfigEnums.ShopTabs.Packs;

	string IConfigShopPack.Category => null;

	int IConfigShopPack.OpenRank => 0;

	ConfigEnums.ResourceType IConfigShopPack.ResourceType => ConfigEnums.ResourceType.Experience;

	public IEnumerable<IConfigStatisticCondition> Conditions => null;

	ConfigEnums.ShopStockLimitType IConfigShopPack.StockLimitType => ConfigEnums.ShopStockLimitType.Unlimited;

	int IConfigShopPack.Stock => 0;

	int IConfigShopPack.CoolDown => 0;

	int IConfigShopPack.Price => 0;

	public int Discount => 0;

	string IConfigShopPack.TagSprite => null;

	string IConfigShopPack.LootPackageId => null;

	IGameItemGroup IConfigShopPack.GameItemGroup => null;

	public string ProductId => null;

	public int Profit => 0;

	string IConfigShopPack.SoftCurrency => null;

	public ConfigEnums.ShopPriceType PriceType { get; private set; }

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	private void SetTag(string tag)
	{
	}
}
