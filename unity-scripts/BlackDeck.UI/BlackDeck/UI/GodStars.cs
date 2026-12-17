using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class GodStars : BaseElement
{
	[SerializeField]
	private List<GodStar> stars;

	public void Setup(int rank, bool isShowPromoteEffect = false, bool isHidePromoteEffect = false)
	{
	}

	public override void ResetElement()
	{
	}

	public void ShowInfoOnTap()
	{
	}
}
