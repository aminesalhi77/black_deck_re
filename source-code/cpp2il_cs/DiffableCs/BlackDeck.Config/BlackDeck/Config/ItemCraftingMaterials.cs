namespace BlackDeck.Config;

public class ItemCraftingMaterials : IItemCraftingMaterials
{
	[SerializeField]
	private ResourceType craftingMaterial; //Field offset: 0x10
	[SerializeField]
	private int count; //Field offset: 0x14

	public override int Count
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override ResourceType CraftingMaterial
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ItemCraftingMaterials() { }

	public override int get_Count() { }

	public override ResourceType get_CraftingMaterial() { }

	public override void set_Count(int value) { }

	public override void set_CraftingMaterial(ResourceType value) { }

}

