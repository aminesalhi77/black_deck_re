using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public sealed class CardSkinParamPanel : BaseElement
{
	[SerializeField]
	private TMP_Text paramNameText;

	[SerializeField]
	private TMP_Text valueText;

	[Space]
	[SerializeField]
	private UpgradeParamEffect paramEffect;

	private const string UpgradeFormat = "{0} <size=110%><sprite name=Arrow></size><color=#54FF00> {1}";

	private bool _isUpgradeState;

	public void Setup(string paramName)
	{
	}

	public void SetupValue(string value)
	{
	}

	public void SetupUpgradeValue(string oldValue, string currentValue)
	{
	}

	public override void ResetElement()
	{
	}

	public void PlayAnimation()
	{
	}
}
