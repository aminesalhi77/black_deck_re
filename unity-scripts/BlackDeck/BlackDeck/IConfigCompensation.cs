using System;
using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigCompensation
{
	string LetterId { get; }

	DateTime? StartDate { get; }

	DateTime? EndDate { get; }

	IConfigCompensationGlobal GlobalCompensation { get; }

	IReadOnlyList<IConfigCompensationCard> CardCompensations { get; }

	IReadOnlyList<IConfigCompensationSetBonus> SetBonusCompensations { get; }

	IReadOnlyList<IConfigCompensationArtifact> ArtifactCompensations { get; }
}
