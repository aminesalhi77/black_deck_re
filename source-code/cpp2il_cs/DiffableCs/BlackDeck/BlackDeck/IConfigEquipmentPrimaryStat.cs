namespace BlackDeck;

public interface IConfigEquipmentPrimaryStat : IConfigEquipmentSecondaryStat, IEquipmentSlotConfig
{

	public int Level
	{
		 get { } //Length: 0
	}

	public int get_Level() { }

}

