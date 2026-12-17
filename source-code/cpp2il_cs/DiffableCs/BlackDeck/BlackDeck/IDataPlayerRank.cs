namespace BlackDeck;

[NullableContext(1)]
public interface IDataPlayerRank
{

	public int Exp
	{
		 get { } //Length: 0
	}

	public int ExpSum
	{
		 get { } //Length: 0
	}

	public IDataLootConfig ProgressReward
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IDataLootConfig> Rewards
	{
		 get { } //Length: 0
	}

	public int Stamina
	{
		 get { } //Length: 0
	}

	public int StaminaRefill
	{
		 get { } //Length: 0
	}

	public int get_Exp() { }

	public int get_ExpSum() { }

	public IDataLootConfig get_ProgressReward() { }

	public IReadOnlyList<IDataLootConfig> get_Rewards() { }

	public int get_Stamina() { }

	public int get_StaminaRefill() { }

}

