using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class RarityFrame : BaseElement
{
	[SerializeField]
	private Image rarityFrameImage;

	public void Setup(int rarityIndex)
	{
	}

	public Color GetColor(int rarityIndex)
	{
		return default;
	}

	public void SetColor(Color color)
	{
	}
}
