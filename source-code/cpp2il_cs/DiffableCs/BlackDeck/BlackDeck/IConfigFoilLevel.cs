namespace BlackDeck;

public interface IConfigFoilLevel
{

	public float CriticalChance
	{
		 get { } //Length: 0
	}

	public float CriticalDamage
	{
		 get { } //Length: 0
	}

	public int FoilLevel
	{
		 get { } //Length: 0
	}

	public float Power
	{
		 get { } //Length: 0
	}

	public float get_CriticalChance() { }

	public float get_CriticalDamage() { }

	public int get_FoilLevel() { }

	public float get_Power() { }

	public int GetFoilLevelPrice(RarityType rarityType) { }

}

