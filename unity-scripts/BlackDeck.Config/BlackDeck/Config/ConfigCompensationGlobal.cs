using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class ConfigCompensationGlobal : ConfigCompensationBase, IConfigCompensationGlobal, IConfigCompensationBase
{
	[SerializeField]
	private int minRank;

	public int MinRank => 0;
}
