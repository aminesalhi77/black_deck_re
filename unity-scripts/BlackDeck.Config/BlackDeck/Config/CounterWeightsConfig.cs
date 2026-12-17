using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class CounterWeightsConfig
{
	[SerializeField]
	[FromCsv("Level")]
	private int level;

	[SerializeField]
	private List<int> weights;

	public int Level => 0;

	public List<int> Weights => null;

	public void Add(int weight)
	{
	}
}
