namespace BlackDeck;

[NullableContext(1)]
public interface IDataLootConfig
{

	public int Limit
	{
		 get { } //Length: 0
	}

	public LootMode Mode
	{
		 get { } //Length: 0
	}

	public string ParameterA
	{
		 get { } //Length: 0
	}

	public int ParameterB
	{
		 get { } //Length: 0
	}

	public int ParameterC
	{
		 get { } //Length: 0
	}

	public int get_Limit() { }

	public LootMode get_Mode() { }

	public string get_ParameterA() { }

	public int get_ParameterB() { }

	public int get_ParameterC() { }

}

