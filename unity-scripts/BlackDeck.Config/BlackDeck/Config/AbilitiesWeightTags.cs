using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class AbilitiesWeightTags : IAbilitiesWeightTags
{
	[SerializeField]
	private int weight;

	[SerializeField]
	private List<string> tags;

	public int Weight => 0;

	public List<string> Tags => null;
}
