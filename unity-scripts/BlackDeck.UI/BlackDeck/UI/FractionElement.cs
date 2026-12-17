using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class FractionElement : BaseElement
{
	[SerializeField]
	private Color maxBonusColor;

	[SerializeField]
	private DownloadImage fractionImage;

	[SerializeField]
	private TextMeshProUGUI level;

	[SerializeField]
	private TextMeshProUGUI maxText;

	[SerializeField]
	private TextMeshProUGUI bonusValue;

	[SerializeField]
	private Image background;

	[SerializeField]
	private Image circle;

	[SerializeField]
	private Image heart;

	[SerializeField]
	private GameObject selectFrame;

	[SerializeField]
	private GameObject maxLevelHeard;

	[CompilerGenerated]
	private static Action<FractionElement> m_OnSelectedChanged;

	private IFeatureTownHall _featureTownHall;

	public FractionSettings FractionSettings;

	public ConfigEnums.FractionType FractionType;

	private bool isFirst;

	private string BonusText => null;

	private string CurrentLevelText => null;

	public static event Action<FractionElement> OnSelectedChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public override void OnCreate()
	{
	}

	public void Setup(FractionSettings fractionSettings, ConfigEnums.FractionType fractionType)
	{
	}

	public override void ResetElement()
	{
	}

	public void ChangeColor(FractionSettings fractionSettings)
	{
	}

	private void Upgraded(ConfigEnums.FractionType fractionType)
	{
	}

	private void SelectElement(FractionElement element)
	{
	}

	private void CheckLevel()
	{
	}

	private void CheckMaxLevel()
	{
	}

	[UsedImplicitly]
	public void OnCLick()
	{
	}

	private void OnDestroy()
	{
	}
}
