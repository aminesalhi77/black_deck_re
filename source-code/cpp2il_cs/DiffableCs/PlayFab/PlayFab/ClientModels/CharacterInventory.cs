namespace PlayFab.ClientModels;

[Nullable(0)]
[NullableContext(1)]
public class CharacterInventory : PlayFabBaseModel
{
	public string CharacterId; //Field offset: 0x10
	public List<ItemInstance> Inventory; //Field offset: 0x18

	public CharacterInventory() { }

}

