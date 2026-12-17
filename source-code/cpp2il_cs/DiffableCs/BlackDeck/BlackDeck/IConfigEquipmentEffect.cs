namespace BlackDeck;

public interface IConfigEquipmentEffect
{

	public EquipmentAttributeType Type
	{
		 get { } //Length: 0
	}

	public int Value
	{
		 get { } //Length: 0
	}

	public EquipmentAttributeType get_Type() { }

	public int get_Value() { }

}

