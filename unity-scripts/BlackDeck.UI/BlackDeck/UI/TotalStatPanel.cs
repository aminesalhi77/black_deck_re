using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class TotalStatPanel : BaseElement
{
	[SerializeField]
	private TMP_Text strenghtStatText;

	[SerializeField]
	private TMP_Text critDamageStatText;

	[SerializeField]
	private TMP_Text critChanceStatText;

	[SerializeField]
	private TMP_Text antiCritDamageStatText;

	[SerializeField]
	private TMP_Text antiCritChanceStatText;

	[Space]
	[SerializeField]
	private LayoutElement strenghtStatLayoutElement;

	[SerializeField]
	private LayoutElement critDamageStatLayoutElement;

	[SerializeField]
	private LayoutElement critChanceStatLayoutElement;

	[SerializeField]
	private LayoutElement antiCritDamageStatLayoutElement;

	[SerializeField]
	private LayoutElement antiCritChanceStatLayoutElement;

	[Space]
	[SerializeField]
	private float layoutWidthDefault;

	[SerializeField]
	private float layoutWidthTraitsLocked;

	[SerializeField]
	[Space]
	private string goodFormatString;

	public void Setup(BigNumber strengthValue, float critDamageValue, float critChanceValue, float antiCritDamageValue, float antiCritChanceValue, bool isFormat = true)
	{
	}

	public void Setup()
	{
	}

	private void SetupLayout()
	{
	}

	private void SetupText(TMP_Text statText, BigNumber statValue, bool isFormat)
	{
	}

	private void SetupText(TMP_Text statText, float statValue, bool isFormat)
	{
	}
}
