using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class EquipmentRarityConfig : IEquipmentRarityConfig
{
	[SerializeField]
	private EquipmentRarity rarity;

	[SerializeField]
	private Color mainColor;

	[SerializeField]
	private Color backGroundColor;

	public EquipmentRarity Rarity => EquipmentRarity.None;

	public Color MainColor => default;

	public Color BackGroundColor => default;
}
