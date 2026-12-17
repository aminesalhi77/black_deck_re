using System.Collections.Generic;

namespace BlackDeck;

public interface IConfigAbilityLimitEffectValue
{
	IReadOnlyList<IAbilitiesTargetTags> LimitTargetTags { get; }
}
