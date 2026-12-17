using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class RarityMultiplierConfig
{
	[SerializeField]
	[FromCsv("Rarity")]
	private EquipmentRarity rarity;

	[SerializeField]
	[FromCsv("Rarity multiplier")]
	private float multiplier;

	public EquipmentRarity Rarity => EquipmentRarity.None;

	public float Multiplier => 0f;
}
