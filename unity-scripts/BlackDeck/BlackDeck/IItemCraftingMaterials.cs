namespace BlackDeck;

public interface IItemCraftingMaterials
{
	int Count { get; set; }

	ConfigEnums.ResourceType CraftingMaterial { get; set; }
}
