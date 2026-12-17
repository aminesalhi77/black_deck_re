using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TrophyRoadEventBar : BaseElement
{
	[SerializeField]
	private Slider eventProgressSlider;

	[SerializeField]
	private GameObject uncompletedState;

	[SerializeField]
	private GameObject completedState;

	public void Setup(float progressValue)
	{
	}

	public override void ResetElement()
	{
	}
}
