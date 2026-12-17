namespace BlackDeck.Config;

public class SlotMultiplierConfig
{
	[FromCsv("Slot")]
	[SerializeField]
	private EquipmentSlot slot; //Field offset: 0x10
	[FromCsv("Slot multiplier")]
	[SerializeField]
	private float multiplier; //Field offset: 0x14

	public float Multiplier
	{
		 get { } //Length: 8
	}

	public EquipmentSlot Slot
	{
		 get { } //Length: 8
	}

	public SlotMultiplierConfig() { }

	public float get_Multiplier() { }

	public EquipmentSlot get_Slot() { }

}

