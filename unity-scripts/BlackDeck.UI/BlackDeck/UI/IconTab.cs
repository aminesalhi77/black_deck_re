using UnityEngine;

namespace BlackDeck.UI;

public class IconTab : PoolElement
{
	[SerializeField]
	private SwapStateButton button;

	[SerializeField]
	private DownloadImage icon;

	public SwapStateButton Button => null;

	public void Setup(string spriteName)
	{
	}

	public override void ResetElement()
	{
	}
}
