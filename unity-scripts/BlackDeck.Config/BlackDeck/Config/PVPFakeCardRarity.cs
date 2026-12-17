using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class PVPFakeCardRarity : IPVPFakeCardRarity
{
	[SerializeField]
	private ConfigEnums.RarityType rarity;

	[SerializeField]
	private int weight;

	public ConfigEnums.RarityType Rarity => ConfigEnums.RarityType.None;

	public int Weight => 0;
}
