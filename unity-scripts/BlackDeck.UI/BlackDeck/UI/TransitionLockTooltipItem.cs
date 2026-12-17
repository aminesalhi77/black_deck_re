using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TransitionLockTooltipItem : TransitionTooltipItem
{
	[SerializeField]
	[Header("Lock Tooltip Item Components")]
	private RectTransform buttonRect;

	[SerializeField]
	private TMP_Text lockText;

	public RectTransform ButtonRect => null;

	public void SetupButtonText(string text)
	{
	}

	public override void ResetElement()
	{
	}
}
