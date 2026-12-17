using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels;

[Serializable]
public class SubtractInventoryItemsRequest : PlayFabRequestCommon
{
	public int Amount;

	public string CollectionId;

	public Dictionary<string, string> CustomTags;

	public bool DeleteEmptyStacks;

	public EntityKey Entity;

	public string IdempotencyId;

	public InventoryItemReference Item;
}
