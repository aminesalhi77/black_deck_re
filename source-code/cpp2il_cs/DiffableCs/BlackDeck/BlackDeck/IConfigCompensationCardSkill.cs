namespace BlackDeck;

public interface IConfigCompensationCardSkill : IConfigCompensationBase
{

	public bool ResetSkill
	{
		 get { } //Length: 0
	}

	public AbilitySlot SkillSlot
	{
		 get { } //Length: 0
	}

	public bool get_ResetSkill() { }

	public AbilitySlot get_SkillSlot() { }

}

