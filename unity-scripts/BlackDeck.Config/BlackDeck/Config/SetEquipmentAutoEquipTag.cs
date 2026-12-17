using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal sealed class SetEquipmentAutoEquipTag : IConfigSetEquipmentAutoEquipTag
{
	[SerializeField]
	private string tag;

	[SerializeField]
	private float weight;

	string IConfigSetEquipmentAutoEquipTag.Tag => null;

	float IConfigSetEquipmentAutoEquipTag.Weight => 0f;
}
