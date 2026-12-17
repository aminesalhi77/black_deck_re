using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigCompensationCard : ConfigCompensationBase, IConfigCompensationCard, IConfigCompensationBase
{
	[SerializeField]
	private string cardId;

	[SerializeField]
	private List<ConfigCompensationCardSkill> skillCompensations;

	public string CardId => null;

	public IReadOnlyList<IConfigCompensationCardSkill> SkillCompensations => null;
}
