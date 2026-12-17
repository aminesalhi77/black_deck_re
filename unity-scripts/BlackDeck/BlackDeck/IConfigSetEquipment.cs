using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IConfigSetEquipment
{
	string Id { get; }

	string IconName { get; }

	string TextIconName { get; }

	Color IconColor { get; }

	ConfigEnums.FractionType Fraction { get; }

	string NameLocKey { get; }

	string DescriptionLocKey { get; }

	int CountToBonus { get; }

	IReadOnlyList<IConfigEquipmentEffect> Effects { get; }

	IReadOnlyList<IConfigAbilityBase> Abilities { get; }

	float AutoEquipWeight { get; }

	IReadOnlyList<IConfigSetEquipmentAutoEquipTag> AutoEquipTags { get; }

	IReadOnlyList<IConfigEquipmentElement> EquipmentElement { get; }

	IConfigEquipmentElement GetEquipmentElementConfig(EquipmentSlot slot);
}
