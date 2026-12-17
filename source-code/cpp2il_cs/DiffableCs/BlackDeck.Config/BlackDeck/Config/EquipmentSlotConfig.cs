namespace BlackDeck.Config;

public abstract class EquipmentSlotConfig : IEquipmentSlotConfig
{
	[SerializeField]
	private EquipmentSlot slot; //Field offset: 0x10
	private Nullable<Boolean> _isEquipment; //Field offset: 0x14

	public override bool IsEquipment
	{
		 get { } //Length: 180
	}

	public override EquipmentSlot Slot
	{
		 get { } //Length: 8
	}

	protected EquipmentSlotConfig(EquipmentSlot slot) { }

	public override bool get_IsEquipment() { }

	public override EquipmentSlot get_Slot() { }

	public bool IsCheckSlot(EquipmentSlot checkSlot) { }

}

