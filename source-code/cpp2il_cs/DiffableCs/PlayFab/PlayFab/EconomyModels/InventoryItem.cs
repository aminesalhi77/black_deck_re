namespace PlayFab.EconomyModels;

[Nullable(0)]
[NullableContext(1)]
public class InventoryItem : PlayFabBaseModel
{
	public int Amount; //Field offset: 0x10
	public string Id; //Field offset: 0x18
	public string StackId; //Field offset: 0x20
	public string Type; //Field offset: 0x28

	public InventoryItem() { }

}

