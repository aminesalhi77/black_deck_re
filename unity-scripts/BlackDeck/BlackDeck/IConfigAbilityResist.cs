using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigAbilityResist
{
	IReadOnlyList<IAbilitiesTargetTags> ResistTargetTags { get; }
}
