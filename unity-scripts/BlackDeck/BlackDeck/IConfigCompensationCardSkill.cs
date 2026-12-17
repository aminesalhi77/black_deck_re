namespace BlackDeck;

public interface IConfigCompensationCardSkill : IConfigCompensationBase
{
	ConfigEnums.AbilitySlot SkillSlot { get; }

	bool ResetSkill { get; }
}
