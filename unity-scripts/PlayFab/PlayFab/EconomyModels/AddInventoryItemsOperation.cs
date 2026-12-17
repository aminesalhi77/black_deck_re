using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels;

[Serializable]
public class AddInventoryItemsOperation : PlayFabBaseModel
{
	public int Amount;

	public InventoryItemReference Item;
}
