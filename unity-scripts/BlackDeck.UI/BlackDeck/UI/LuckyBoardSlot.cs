using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class LuckyBoardSlot : MonoBehaviour
{
	[SerializeField]
	private LootItem gameItem;

	[SerializeField]
	private Image glow;

	[SerializeField]
	private Image winGlow;

	[SerializeField]
	private CanvasGroup bestLabel;

	public bool IsBest
	{
		set
		{
		}
	}

	public Image Glow => null;

	public Image WinGlow => null;

	public void SetItem(IDataModelItem item)
	{
	}

	public void ResetElement()
	{
	}
}
