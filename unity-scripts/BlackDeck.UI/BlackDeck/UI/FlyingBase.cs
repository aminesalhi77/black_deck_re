using UnityEngine;

namespace BlackDeck.UI;

public abstract class FlyingBase : PoolElement
{
	[SerializeField]
	private DownloadImage image;

	public void SetSprite(string spriteName)
	{
	}

	public override void ResetElement()
	{
	}
}
