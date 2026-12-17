namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCompensationCard : IConfigCompensationBase
{

	public string CardId
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCompensationCardSkill> SkillCompensations
	{
		 get { } //Length: 0
	}

	public string get_CardId() { }

	public IReadOnlyList<IConfigCompensationCardSkill> get_SkillCompensations() { }

}

