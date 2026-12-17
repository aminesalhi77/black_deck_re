using UnityEngine;

namespace BlackDeck.UI;

public class IconElement : PoolElement
{
	[SerializeField]
	private DownloadImage icon;

	private const float IconFrontScale = 1.5f;

	public void Setup(bool isBack, int iconNumber)
	{
	}

	public override void ResetElement()
	{
	}
}
