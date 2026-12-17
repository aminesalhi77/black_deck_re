using UnityEngine;

namespace BlackDeck.UI;

public class TrophyRoadLevelPanel : PoolElement
{
	[SerializeField]
	private TrophyRoadLevelItem levelItem;

	[SerializeField]
	private TrophyRoadRewardItem levelRewardItem;

	[SerializeField]
	private Transform leftSideTransform;

	[SerializeField]
	private Transform rightSideStateTransform;

	[SerializeField]
	private RectTransform lineRect;

	[SerializeField]
	private Vector2 lineOffset;

	public void Setup(TrophyRoadDynamicGridController controller)
	{
	}

	public override void ResetElement()
	{
	}
}
