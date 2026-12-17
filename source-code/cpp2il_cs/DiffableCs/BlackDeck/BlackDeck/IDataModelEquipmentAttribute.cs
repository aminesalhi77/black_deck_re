namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelEquipmentAttribute
{

	public bool IsPercent
	{
		 get { } //Length: 0
	}

	public int Level
	{
		 get { } //Length: 0
	}

	public string NameLoc
	{
		 get { } //Length: 0
	}

	public string NameShortLoc
	{
		 get { } //Length: 0
	}

	public EquipmentAttributeType Type
	{
		 get { } //Length: 0
	}

	public float Value
	{
		 get { } //Length: 0
	}

	public bool get_IsPercent() { }

	public int get_Level() { }

	public string get_NameLoc() { }

	public string get_NameShortLoc() { }

	public EquipmentAttributeType get_Type() { }

	public float get_Value() { }

}

