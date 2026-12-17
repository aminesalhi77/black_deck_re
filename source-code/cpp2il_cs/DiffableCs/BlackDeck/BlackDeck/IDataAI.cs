namespace BlackDeck;

public interface IDataAI
{

	public float Aggressiveness
	{
		 get { } //Length: 0
	}

	public float ErrorChance
	{
		 get { } //Length: 0
	}

	public float Level
	{
		 get { } //Length: 0
	}

	public AIMode Mode
	{
		 get { } //Length: 0
	}

	public float PerfectChance
	{
		 get { } //Length: 0
	}

	public float RangedMultiplier
	{
		 get { } //Length: 0
	}

	public float get_Aggressiveness() { }

	public float get_ErrorChance() { }

	public float get_Level() { }

	public AIMode get_Mode() { }

	public float get_PerfectChance() { }

	public float get_RangedMultiplier() { }

}

