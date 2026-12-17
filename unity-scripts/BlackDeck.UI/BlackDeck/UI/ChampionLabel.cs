using UnityEngine;

namespace BlackDeck.UI;

public class ChampionLabel : BaseElement
{
	[SerializeField]
	private GameObject notChampionState;

	private IFeatureGuildWar _featureGuildWar;

	public override void OnCreate()
	{
	}

	public void Setup(string warId)
	{
	}
}
