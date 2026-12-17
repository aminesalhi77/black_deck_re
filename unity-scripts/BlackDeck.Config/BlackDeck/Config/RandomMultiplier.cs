using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class RandomMultiplier : IConfigRandomMultiplier
{
	[SerializeField]
	private EquipmentAttributeType attributeType;

	[FromCsv("Min")]
	[SerializeField]
	private float min;

	[FromCsv("Max")]
	[SerializeField]
	private float max;

	public EquipmentAttributeType AttributeType => EquipmentAttributeType.None;

	public float Min => 0f;

	public float Max => 0f;

	public RandomMultiplier(EquipmentAttributeType attributeType)
	{
	}
}
