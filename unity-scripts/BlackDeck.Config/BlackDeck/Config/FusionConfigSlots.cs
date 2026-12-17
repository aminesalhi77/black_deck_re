using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class FusionConfigSlots : IConfigFuseResources
{
	[SerializeField]
	internal string cardId;

	[SerializeField]
	internal int level;

	[SerializeField]
	internal int rank;

	[SerializeField]
	internal int ascension;

	string IConfigFuseResources.CardId => null;

	int IConfigFuseResources.Level => 0;

	int IConfigFuseResources.Rank => 0;

	int IConfigFuseResources.Ascension => 0;

	public FusionConfigSlots(string cardId, int level, int rank, int ascension)
	{
	}
}
