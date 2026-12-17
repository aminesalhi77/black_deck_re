namespace BlackDeck;

[NullableContext(1)]
public interface IConfigAbilitySummoning
{

	public bool AllowDeck
	{
		 get { } //Length: 0
	}

	public bool OpponentSide
	{
		 get { } //Length: 0
	}

	public AbilitySkillsInheritSource SkillsInheritSource
	{
		 get { } //Length: 0
	}

	public IConfigCard SummonCard
	{
		 get { } //Length: 0
	}

	public int SummonCount
	{
		 get { } //Length: 0
	}

	public AbilitySummonSource SummonSource
	{
		 get { } //Length: 0
	}

	public bool get_AllowDeck() { }

	public bool get_OpponentSide() { }

	public AbilitySkillsInheritSource get_SkillsInheritSource() { }

	public IConfigCard get_SummonCard() { }

	public int get_SummonCount() { }

	public AbilitySummonSource get_SummonSource() { }

}

