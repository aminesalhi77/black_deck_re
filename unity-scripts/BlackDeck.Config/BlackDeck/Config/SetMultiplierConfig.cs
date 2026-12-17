using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class SetMultiplierConfig
{
	[FromCsv("Set")]
	[SerializeField]
	private string setId;

	[SerializeField]
	[FromCsv("Set multiplier")]
	private float multiplier;

	public string SetId => null;

	public float Multiplier => 0f;
}
