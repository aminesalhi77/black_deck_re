namespace BlackDeck;

public interface ICardLevelProgress
{

	public int AddExp
	{
		 get { } //Length: 0
	}

	public int Damage
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int Exp
	{
		 get { } //Length: 0
	}

	public bool IsKilled
	{
		 get { } //Length: 0
	}

	public int Level
	{
		 get { } //Length: 0
	}

	public int PointsFromKill
	{
		 get { } //Length: 0
	}

	public int PrevExp
	{
		 get { } //Length: 0
	}

	public int PrevLevel
	{
		 get { } //Length: 0
	}

	public int get_AddExp() { }

	public int get_Damage() { }

	public int get_Exp() { }

	public bool get_IsKilled() { }

	public int get_Level() { }

	public int get_PointsFromKill() { }

	public int get_PrevExp() { }

	public int get_PrevLevel() { }

	public void set_Damage(int value) { }

}

