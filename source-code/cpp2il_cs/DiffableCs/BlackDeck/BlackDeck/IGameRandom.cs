namespace BlackDeck;

public interface IGameRandom
{

	public float Value
	{
		 get { } //Length: 0
	}

	public float get_Value() { }

	public double Next() { }

	public int Next(int maxValue) { }

	public int Range(int minInclude, int maxExclude) { }

	public float Range(float minInclude, float maxExclude) { }

}

