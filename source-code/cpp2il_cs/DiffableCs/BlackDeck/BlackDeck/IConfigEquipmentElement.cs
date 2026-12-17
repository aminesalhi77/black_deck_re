namespace BlackDeck;

[NullableContext(1)]
public interface IConfigEquipmentElement
{

	public string IconName
	{
		 get { } //Length: 0
	}

	public string NameKey
	{
		 get { } //Length: 0
	}

	public EquipmentSlot Slot
	{
		 get { } //Length: 0
	}

	public string get_IconName() { }

	public string get_NameKey() { }

	public EquipmentSlot get_Slot() { }

}

