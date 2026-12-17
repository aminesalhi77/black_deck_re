using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class SummonDropRateTitle : PoolElement
{
	[CompilerGenerated]
	private static Action<SummonDropRateTitle> m_OnOpenChanged;

	private const string FeaturedLocalizationKey = "Windows.SummonDropRates.Featured";

	[SerializeField]
	[Header("Texts")]
	private TMP_Text starsText;

	[SerializeField]
	private TMP_Text rarityText;

	[SerializeField]
	private TMP_Text featuredText;

	[SerializeField]
	private TMP_Text chanceText;

	[SerializeField]
	private GameObject textGlow;

	[SerializeField]
	private GameObject panelGlow;

	[SerializeField]
	private GameObject x2Icon;

	[Header("Foldout")]
	[SerializeField]
	private DefaultButton contentSwitchButton;

	[SerializeField]
	private Image contentSwitchImage;

	[SerializeField]
	private Sprite contentClosedIcon;

	[SerializeField]
	private Sprite contentOpenedIcon;

	private ILocalization _localization;

	private IConfigSummon _summonConfig;

	private IFeatureSummon _featureSummon;

	private bool _isContentOpen;

	private string _summonRarityType;

	private SummonDropRateContent _content;

	public bool IsOpen => false;

	public string RarityType => null;

	public static event Action<SummonDropRateTitle> OnOpenChanged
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

	public void Setup(ConfigEnums.RarityType rarityType, ConfigEnums.SummonRarityType summonRarityType, float chance, bool isIncreasedChances, bool isUnfolded, SummonDropRateContent content)
	{
	}

	private void SetRarityText(ConfigEnums.RarityType rarityType, ConfigEnums.SummonRarityType summonRarityType)
	{
	}

	private void SetStarsText(ConfigEnums.RarityType rarityType, ConfigEnums.SummonRarityType summonRarityType)
	{
	}

	private void SetChanceText(float chance, bool isIncreasedChances, ConfigEnums.SummonRarityType summonRarityType)
	{
	}

	public void OnFoldoutButtonClick()
	{
	}

	private void SetFoldState(bool isOpen)
	{
	}

	private string GetCardType(ConfigEnums.SummonRarityType rarity)
	{
		return null;
	}

	private void OnValidate()
	{
	}
}
