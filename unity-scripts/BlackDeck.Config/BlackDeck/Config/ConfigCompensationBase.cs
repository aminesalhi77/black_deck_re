using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigCompensationBase : IConfigCompensationBase
{
	[SerializeField]
	private List<MailLootConfig> loot;

	[SerializeField]
	private float ltv;

	public IReadOnlyList<IDataLootConfig> Loot => null;

	public float Ltv => 0f;
}
