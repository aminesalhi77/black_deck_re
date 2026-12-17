using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class UpgradeParamPanel : BaseElement
{
	[SerializeField]
	private CanvasGroup normalState;

	[SerializeField]
	private CanvasGroup upgradeState;

	[SerializeField]
	private TMP_Text paramNormalText;

	[SerializeField]
	private TMP_Text paramUpgradeText;

	[SerializeField]
	private TMP_Text paramUpgradeUpgradeText;

	public bool IsUpgradeState { get; private set; }

	public void Setup(string oldValue, string currentValue)
	{
	}

	public override void ResetElement()
	{
	}
}
