using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class CodexFractionPanel : PoolElement
{
	[SerializeField]
	private FractionIcon fractionIcon;

	[SerializeField]
	private TMP_Text fractionNameText;

	[SerializeField]
	private TMP_Text cardCounterText;

	[SerializeField]
	private Image background1;

	[SerializeField]
	private Image background2;

	[SerializeField]
	private GameObject alertState;

	[SerializeField]
	private GameObject gemAlert;

	[SerializeField]
	private ScaleAnim scaleAnim;

	[SerializeField]
	private List<Color> fractionColors;

	private ConfigEnums.FractionType _fraction;

	private IFeatureCodex _featureCodex;

	private int _newCount;

	public override void OnCreate()
	{
	}

	internal void Setup(ConfigEnums.FractionType fraction)
	{
	}

	public void OnButtonClick()
	{
	}
}
