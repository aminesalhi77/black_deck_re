namespace BlackDeck;

public interface IBattleCardDamageInfo
{

	public bool IsBlock
	{
		 get { } //Length: 0
	}

	public bool IsCritical
	{
		 get { } //Length: 0
	}

	public bool IsEvasion
	{
		 get { } //Length: 0
	}

	public bool IsParry
	{
		 get { } //Length: 0
	}

	public bool IsTankArmor
	{
		 get { } //Length: 0
	}

	public BigNumber Value
	{
		 get { } //Length: 0
	}

	public bool get_IsBlock() { }

	public bool get_IsCritical() { }

	public bool get_IsEvasion() { }

	public bool get_IsParry() { }

	public bool get_IsTankArmor() { }

	public BigNumber get_Value() { }

}

