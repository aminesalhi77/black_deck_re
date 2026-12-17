using UnityEngine;

namespace BlackDeck.UI;

public class RightMenuPanel : BaseMenuPanel
{
	[SerializeField]
	private WheelOfFortuneWidget wheelOfFortune;

	private IFeatureWheelOfFortune _featureWheelOfFortune;

	public override void OnCreate()
	{
	}

	protected override bool IsNeedShow(GameObject go)
	{
		return false;
	}
}
