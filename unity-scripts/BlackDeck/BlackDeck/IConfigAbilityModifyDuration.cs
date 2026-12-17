using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigAbilityModifyDuration
{
	IReadOnlyList<IAbilitiesTargetTags> AbilityTargetTags { get; }
}
