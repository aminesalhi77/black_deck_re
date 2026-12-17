namespace BlackDeck.Config;

internal class RankData
{
	[Nullable(1)]
	public string Name; //Field offset: 0x10
	public int Rank; //Field offset: 0x18
	public int Strength; //Field offset: 0x1C
	public int Attack; //Field offset: 0x20
	public int Passive1; //Field offset: 0x24

	public RankData() { }

}

