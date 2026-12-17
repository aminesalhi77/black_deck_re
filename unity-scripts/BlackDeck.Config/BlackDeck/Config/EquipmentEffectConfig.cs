using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class EquipmentEffectConfig : IConfigEquipmentEffect
{
	[SerializeField]
	private EquipmentAttributeType _type;

	[SerializeField]
	private int _value;

	public EquipmentAttributeType Type => EquipmentAttributeType.None;

	public int Value => 0;
}
