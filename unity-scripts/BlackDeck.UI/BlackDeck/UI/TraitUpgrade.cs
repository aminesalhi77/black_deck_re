using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class TraitUpgrade : BaseElement
{
	[SerializeField]
	private TraitIcon traitIcon;

	[SerializeField]
	private GameObject epicState;

	[SerializeField]
	private GameObject legengaryState;

	[SerializeField]
	private List<TraitUpgradeLevel> traitEpicsLevels;

	[SerializeField]
	private List<TraitUpgradeLevel> traitLegengaryLevels;

	public void Setup(int traitLevel, int traitLevelMax)
	{
	}

	public override void ResetElement()
	{
	}
}
