using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigAbilityModifyValue
{
	IReadOnlyList<IAbilitiesTargetTags> AbilityTargetTags { get; }
}
