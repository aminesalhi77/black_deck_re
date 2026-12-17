using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IDataModelEquipment
{
	ulong Id { get; }

	EquipmentSlot EquipmentSlot { get; }

	EquipmentRarity Rarity { get; }

	int Rank { get; }

	int Level { get; }

	bool IsOld { get; }

	string IdAttributeConfig { get; }

	IReadOnlyList<IDataModelEquipmentAttribute> Attributes { get; }

	string SetId { get; }

	IConfigSetEquipment SetConfig { get; }

	ConfigEnums.FractionType FractionType { get; }

	string IconName { get; }

	string NameKey { get; }

	string SetIcon { get; }

	Color SetIconColor { get; }

	string SetNameLocKey { get; }

	string SetDescriptionLocKey { get; }

	int SetCountToBonus { get; }

	bool MultiSelectAttributes { get; set; }

	bool RandomSecondaryAttributes { get; set; }

	EquipmentViewEnum EquipmentView { get; }

	IConfigEquipmentElement EquipmentElementConfig { get; }

	float GetScore(IDeckCard card);

	bool IsSame(object obj);

	bool IsAttackTypes(out ConfigEnums.AttackTypes attackTypes);

	bool IsFractionType(out ConfigEnums.FractionType fractionType);
}
