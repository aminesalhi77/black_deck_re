using UnityEngine;

namespace BlackDeck.UI;

public class ImageElement : PoolElement
{
	[SerializeField]
	private DownloadImage image;

	public void Setup(string sprite, float width, float height)
	{
	}

	public override void ResetElement()
	{
	}
}
