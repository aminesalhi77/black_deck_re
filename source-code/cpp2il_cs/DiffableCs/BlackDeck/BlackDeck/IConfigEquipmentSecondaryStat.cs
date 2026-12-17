namespace BlackDeck;

public interface IConfigEquipmentSecondaryStat : IEquipmentSlotConfig
{

	public EquipmentAttributeType AttributeType
	{
		 get { } //Length: 0
	}

	public int Rank
	{
		 get { } //Length: 0
	}

	public float Value
	{
		 get { } //Length: 0
	}

	public EquipmentAttributeType get_AttributeType() { }

	public int get_Rank() { }

	public float get_Value() { }

}

