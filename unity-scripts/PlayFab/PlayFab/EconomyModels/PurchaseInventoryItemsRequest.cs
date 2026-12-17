using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels;

[Serializable]
public class PurchaseInventoryItemsRequest : PlayFabRequestCommon
{
	public int Amount;

	public string CollectionId;

	public Dictionary<string, string> CustomTags;

	public bool DeleteEmptyStacks;

	public EntityKey Entity;

	public string IdempotencyId;

	public InventoryItemReference Item;

	public List<PurchasePriceAmount> PriceAmounts;

	public string StoreId;
}
