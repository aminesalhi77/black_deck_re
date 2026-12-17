using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigCompensationCard : IConfigCompensationBase
{
	string CardId { get; }

	IReadOnlyList<IConfigCompensationCardSkill> SkillCompensations { get; }
}
