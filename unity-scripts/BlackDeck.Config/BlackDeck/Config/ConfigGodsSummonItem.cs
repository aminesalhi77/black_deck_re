using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGodsSummonItem : IConfigGodsSummonItem
{
	[SerializeField]
	internal string id;

	[SerializeField]
	[FromCsv("DropWeight")]
	internal int dropWeight;

	[SerializeField]
	internal List<ConfigGodsSummonWeight> weights;

	public string Id => null;

	public int DropWeight => 0;

	public IReadOnlyList<IConfigGodsSummonWeight> Weights => null;
}
