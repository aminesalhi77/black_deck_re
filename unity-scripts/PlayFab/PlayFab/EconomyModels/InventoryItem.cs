using System;
using PlayFab.SharedModels;

namespace PlayFab.EconomyModels;

[Serializable]
public class InventoryItem : PlayFabBaseModel
{
	public int Amount;

	public string Id;

	public string StackId;

	public string Type;
}
