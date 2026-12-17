using System;

namespace BlackDeck.Config;

[Serializable]
internal class SummonProbabilityRaw
{
	public ConfigEnums.RarityType rarity;

	public float firstCycleMult;

	public float[] probability;
}
