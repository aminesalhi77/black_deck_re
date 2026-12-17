using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels;

[Serializable]
public class PurchaseInventoryItemsOperation : PlayFabBaseModel
{
	public int Amount;

	public bool DeleteEmptyStacks;

	public InventoryItemReference Item;

	public List<PurchasePriceAmount> PriceAmounts;

	public string StoreId;
}
