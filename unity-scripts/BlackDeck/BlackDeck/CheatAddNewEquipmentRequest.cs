namespace BlackDeck;

public class CheatAddNewEquipmentRequest : BaseRequest<CheatAddNewEquipmentRequest, CheatAddNewEquipmentRequestResult>
{
	public int Count;

	public bool IsRandom;

	public bool IsAccessories;

	public string SetName;

	public EquipmentSlot Slot;

	public ConfigEnums.FractionType FractionType;

	public EquipmentType Type;

	public EquipmentRarity Rarity;

	public int Rank;

	public int Level;

	public bool IsFullSet;
}
