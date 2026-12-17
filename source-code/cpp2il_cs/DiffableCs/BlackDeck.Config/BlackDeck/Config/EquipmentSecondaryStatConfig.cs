namespace BlackDeck.Config;

public class EquipmentSecondaryStatConfig : EquipmentSlotConfig, IConfigEquipmentSecondaryStat, IEquipmentSlotConfig
{
	[SerializeField]
	private int rank; //Field offset: 0x18
	[SerializeField]
	private EquipmentAttributeType attributeType; //Field offset: 0x1C
	[SerializeField]
	private float value; //Field offset: 0x20

	public override EquipmentAttributeType AttributeType
	{
		 get { } //Length: 8
	}

	public override int Rank
	{
		 get { } //Length: 8
	}

	public override float Value
	{
		 get { } //Length: 8
	}

	public EquipmentSecondaryStatConfig(int rank, EquipmentSlot slot, EquipmentAttributeType attributeType, float value) { }

	public override EquipmentAttributeType get_AttributeType() { }

	public override int get_Rank() { }

	public override float get_Value() { }

}

