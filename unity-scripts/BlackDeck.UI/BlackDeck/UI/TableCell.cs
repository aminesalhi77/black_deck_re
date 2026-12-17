using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TableCell : PoolElement
{
	[SerializeField]
	private TMP_Text content;

	[SerializeField]
	private Image background;

	public void Setup(string text, Color color)
	{
	}
}
