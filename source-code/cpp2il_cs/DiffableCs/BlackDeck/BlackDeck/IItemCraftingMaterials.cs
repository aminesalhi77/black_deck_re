namespace BlackDeck;

public interface IItemCraftingMaterials
{

	public int Count
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public ResourceType CraftingMaterial
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int get_Count() { }

	public ResourceType get_CraftingMaterial() { }

	public void set_Count(int value) { }

	public void set_CraftingMaterial(ResourceType value) { }

}

