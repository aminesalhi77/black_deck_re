namespace BlackDeck.Config;

[Nullable(0)]
[NullableContext(1)]
public class ConfigCompensationCard : ConfigCompensationBase, IConfigCompensationCard, IConfigCompensationBase
{
	[SerializeField]
	private string cardId; //Field offset: 0x20
	[SerializeField]
	private List<ConfigCompensationCardSkill> skillCompensations; //Field offset: 0x28

	public override string CardId
	{
		 get { } //Length: 8
	}

	public override IReadOnlyList<IConfigCompensationCardSkill> SkillCompensations
	{
		 get { } //Length: 8
	}

	public ConfigCompensationCard() { }

	public override string get_CardId() { }

	public override IReadOnlyList<IConfigCompensationCardSkill> get_SkillCompensations() { }

}

