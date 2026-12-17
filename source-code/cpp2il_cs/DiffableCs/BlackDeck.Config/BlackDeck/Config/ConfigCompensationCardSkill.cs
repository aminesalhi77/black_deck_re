namespace BlackDeck.Config;

public class ConfigCompensationCardSkill : ConfigCompensationBase, IConfigCompensationCardSkill, IConfigCompensationBase
{
	[SerializeField]
	private AbilitySlot skillSlot; //Field offset: 0x1C
	[SerializeField]
	private bool resetSkill; //Field offset: 0x20

	public override bool ResetSkill
	{
		 get { } //Length: 8
	}

	public override AbilitySlot SkillSlot
	{
		 get { } //Length: 8
	}

	public ConfigCompensationCardSkill() { }

	public override bool get_ResetSkill() { }

	public override AbilitySlot get_SkillSlot() { }

}

