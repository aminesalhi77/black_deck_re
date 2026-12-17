using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigGodsSummonDropType : IConfigGodsSummonDropType
{
	[FromCsv("$Type")]
	[SerializeField]
	internal ConfigEnums.CardTypes type;

	[FromCsv("TopX")]
	[SerializeField]
	internal int topX;

	[FromCsv("DropWeight")]
	[SerializeField]
	internal int dropWeight;

	[SerializeField]
	internal List<ConfigGodsSummonWeight> weights;

	public ConfigEnums.CardTypes Type => ConfigEnums.CardTypes.Unit;

	public int TopX => 0;

	public int DropWeight => 0;

	public IReadOnlyList<IConfigGodsSummonWeight> Weights => null;
}
