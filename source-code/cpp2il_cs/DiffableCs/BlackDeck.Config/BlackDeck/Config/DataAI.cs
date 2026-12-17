namespace BlackDeck.Config;

internal class DataAI : IDataAI
{
	[SerializeField]
	private AIMode mode; //Field offset: 0x10
	[Range(-100, 100)]
	[SerializeField]
	private float level; //Field offset: 0x14
	[Range(0, 100)]
	[SerializeField]
	private float perfectChance; //Field offset: 0x18
	[Range(0, 100)]
	[SerializeField]
	private float errorChance; //Field offset: 0x1C
	[SerializeField]
	private float rangedMultiplier; //Field offset: 0x20
	[SerializeField]
	private float aggressiveness; //Field offset: 0x24

	public override float Aggressiveness
	{
		 get { } //Length: 8
	}

	public override float ErrorChance
	{
		 get { } //Length: 8
	}

	public override float Level
	{
		 get { } //Length: 8
	}

	public override AIMode Mode
	{
		 get { } //Length: 8
	}

	public override float PerfectChance
	{
		 get { } //Length: 8
	}

	public override float RangedMultiplier
	{
		 get { } //Length: 8
	}

	public DataAI(AIMode mode, float level, float perfectChance, float errorChance) { }

	public override float get_Aggressiveness() { }

	public override float get_ErrorChance() { }

	public override float get_Level() { }

	public override AIMode get_Mode() { }

	public override float get_PerfectChance() { }

	public override float get_RangedMultiplier() { }

}

