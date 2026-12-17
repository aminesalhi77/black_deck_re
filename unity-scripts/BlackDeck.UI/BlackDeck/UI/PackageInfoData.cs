using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class PackageInfoData : WindowData
{
	public string PackageId;

	public IReadOnlyList<IDataModelItem>? Loot;

	public string ShopPackId;

	public Color Color;

	public PackageInfoButtonState State;

	public IDataModelItem? LootItem;

	public Action<int> OnClick;

	public bool IsShop;
}
