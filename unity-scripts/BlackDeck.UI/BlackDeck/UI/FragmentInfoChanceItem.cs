using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public sealed class FragmentInfoChanceItem : PoolElement
{
	[SerializeField]
	private TMP_Text chanceText;

	[SerializeField]
	private TMP_Text dropCountText;

	[SerializeField]
	private DownloadImage rarityImage;

	public override void ResetElement()
	{
	}

	public void Setup(string chanceText, string dropCountText, string spriteName)
	{
	}
}
