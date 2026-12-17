using System;
using UnityEngine;

namespace BlackDeck.UI;

[Serializable]
public class RarityFilterButtonData
{
	[SerializeField]
	private ConfigEnums.RarityType rarity;

	[SerializeField]
	private SwapStateButton button;

	public ConfigEnums.RarityType Rarity => ConfigEnums.RarityType.None;

	public SwapStateButton Button => null;
}
