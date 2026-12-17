using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigAbilitySuppress
{
	IReadOnlyList<IAbilitiesTargetTags> SuppressTargetTags { get; }

	bool IsShowFX { get; }
}
