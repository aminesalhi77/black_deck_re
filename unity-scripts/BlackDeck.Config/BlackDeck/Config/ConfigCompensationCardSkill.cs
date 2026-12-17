using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigCompensationCardSkill : ConfigCompensationBase, IConfigCompensationCardSkill, IConfigCompensationBase
{
	[SerializeField]
	private ConfigEnums.AbilitySlot skillSlot;

	[SerializeField]
	private bool resetSkill;

	public ConfigEnums.AbilitySlot SkillSlot => ConfigEnums.AbilitySlot.Attack;

	public bool ResetSkill => false;
}
