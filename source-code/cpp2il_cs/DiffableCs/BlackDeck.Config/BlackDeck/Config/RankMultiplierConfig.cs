namespace BlackDeck.Config;

public class RankMultiplierConfig
{
	[FromCsv("Rank")]
	[SerializeField]
	private int rank; //Field offset: 0x10
	[FromCsv("Rank multiplier")]
	[SerializeField]
	private float multiplier; //Field offset: 0x14

	public float Multiplier
	{
		 get { } //Length: 8
	}

	public int Rank
	{
		 get { } //Length: 8
	}

	public RankMultiplierConfig() { }

	public float get_Multiplier() { }

	public int get_Rank() { }

}

