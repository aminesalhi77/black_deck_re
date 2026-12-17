using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigAbilityDispel
{
	IReadOnlyList<IAbilitiesTargetTags> DispelTargetTags { get; }

	bool IsShowFX { get; }
}
