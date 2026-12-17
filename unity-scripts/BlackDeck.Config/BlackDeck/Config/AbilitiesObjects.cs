using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class AbilitiesObjects : IAbilitiesObjects
{
	[SerializeField]
	private int level;

	[SerializeField]
	private int ascension;

	[SerializeField]
	private List<AbilityBaseObject> abilities;

	public int Level => 0;

	public int Ascension => 0;

	public IReadOnlyList<IConfigAbilityBase> Abilities => null;

	public string ID => null;
}
