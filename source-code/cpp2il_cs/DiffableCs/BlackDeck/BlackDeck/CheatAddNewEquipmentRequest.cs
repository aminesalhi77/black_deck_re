namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public class CheatAddNewEquipmentRequest : BaseRequest<CheatAddNewEquipmentRequest, CheatAddNewEquipmentRequestResult>
{
	public int Count; //Field offset: 0x48
	public bool IsRandom; //Field offset: 0x4C
	public bool IsAccessories; //Field offset: 0x4D
	public string SetName; //Field offset: 0x50
	public EquipmentSlot Slot; //Field offset: 0x58
	public FractionType FractionType; //Field offset: 0x5C
	public EquipmentType Type; //Field offset: 0x60
	public EquipmentRarity Rarity; //Field offset: 0x64
	public int Rank; //Field offset: 0x68
	public int Level; //Field offset: 0x6C
	public bool IsFullSet; //Field offset: 0x70

	public CheatAddNewEquipmentRequest() { }

}

