using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ItemCraftingMaterials : IItemCraftingMaterials
{
	[SerializeField]
	private ConfigEnums.ResourceType craftingMaterial;

	[SerializeField]
	private int count;

	public ConfigEnums.ResourceType CraftingMaterial
	{
		get
		{
			return ConfigEnums.ResourceType.Experience;
		}
		set
		{
		}
	}

	public int Count
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}
}
