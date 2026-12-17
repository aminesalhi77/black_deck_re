using System;
using UnityEngine;

namespace BlackDeck.UI;

[Serializable]
public class AttackFilterButtonData
{
	[SerializeField]
	private ConfigEnums.AttackTypes attackType;

	[SerializeField]
	private SwapStateButton button;

	public ConfigEnums.AttackTypes AttackType => ConfigEnums.AttackTypes.Melee;

	public SwapStateButton Button => null;
}
