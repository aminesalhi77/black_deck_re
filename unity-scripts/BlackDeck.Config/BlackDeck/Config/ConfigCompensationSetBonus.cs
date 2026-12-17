using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigCompensationSetBonus : ConfigCompensationBase, IConfigCompensationSetBonus, IConfigCompensationBase
{
	[SerializeField]
	private string setId;

	public string SetId => null;
}
