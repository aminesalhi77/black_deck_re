using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class AbilitiesTargetTags : IAbilitiesTargetTags
{
	[SerializeField]
	private List<string> tags;

	public List<string> Tags => null;
}
