using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.UI;

public class StarController : BaseElement
{
	[SerializeField]
	[Space]
	private List<DownloadImage> StarsImage;

	public void SetState(int onStars)
	{
	}

	public override void ResetElement()
	{
	}
}
