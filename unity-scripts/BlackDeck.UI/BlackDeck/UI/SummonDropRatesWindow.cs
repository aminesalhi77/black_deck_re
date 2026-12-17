using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SummonDropRatesWindow : BaseWindow
{
	[SerializeField]
	[Header("SummonDropRatesWindow")]
	private SummonDropRateGrid summonDropRateGrid;

	[SerializeField]
	private EffectScroll effectScroll;

	[SerializeField]
	private RectTransform scrollContent;

	[SerializeField]
	private DownloadImage chipIcon;

	[SerializeField]
	private TMP_Text guaranteedChanceText;

	private readonly List<SummonDropRateTitle> _titles;

	private readonly List<SummonDropRateContent> _contents;

	private IAssets _assets;

	private IUI _ui;

	private IModuleConfigCards _cardConfig;

	private IConfig _config;

	private IFeatureSummon _featureSummon;

	private IFeatureLiveOps _featureLiveOps;

	private IFeatureCardCollection _featureCardCollection;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public void Setup(string summonType)
	{
	}

	private void AddRarityGroup(ConfigEnums.RarityType rarityType, ConfigEnums.SummonRarityType summonRarityType, float chance, bool isIncreasedChances, IList<IConfigCard> cards, bool isUnfolded)
	{
	}

	private void SetupPanel(SummonDropRateTitle title, ConfigEnums.RarityType rarityType, ConfigEnums.SummonRarityType summonRarityType, float chance, bool isIncreasedChances, bool isUnfolded, SummonDropRateContent content)
	{
	}

	private void OnPanelOpenChanged(SummonDropRateTitle panel)
	{
	}

	private void OpenCardInfo(IConfigCard cardConfig)
	{
	}

	private Dictionary<ConfigEnums.SummonRarityType, float> CreateChancesByRarityMap(string summonType)
	{
		return null;
	}

	private static Dictionary<ConfigEnums.SummonRarityType, ConfigEnums.SummonRarityType[]> CreateRarityBySummonRarityMap(Dictionary<ConfigEnums.SummonRarityType, List<IDataSummonItem>> summonByRarityMap)
	{
		return null;
	}

	private Dictionary<ConfigEnums.SummonRarityType, List<IDataSummonItem>> CreateSummonByRarityMap(IDataSummonPanelConfig summonTypeConfig)
	{
		return null;
	}

	private (int, int) GetGuaranteedSummonCount(string summonType, IReadOnlyList<IDataSummonItem> summonItems)
	{
		return default;
	}
}
