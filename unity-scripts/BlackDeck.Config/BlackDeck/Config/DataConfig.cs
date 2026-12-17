using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "DataConfig", menuName = "ScriptableObject/Configs/DataConfig", order = 0)]
internal class DataConfig : BaseConfig, IConfigData, IAutoConfigurable
{
	[Header("In-app purchases")]
	[SerializeField]
	private List<InAppPrices> inAppPricesList;

	[SerializeField]
	private List<string> inSubscribePricesList;

	[SerializeField]
	private ExternalPurchaseBonus[] externalPurchaseBonusData;

	[Header("Player ranks")]
	[SerializeField]
	private List<DataPlayerRank> ranksData;

	[Header("Default Data")]
	[SerializeField]
	private List<string> defaultCardIds;

	[SerializeField]
	private List<DataDeckDefault> defaultDeck;

	[SerializeField]
	private int defaultLevelOpen;

	[SerializeField]
	private List<DataResource> defaultResources;

	private IReadOnlyList<IDataResource> _defaultResources;

	private IReadOnlyList<IDataDeckDefault> _defaultDeck;

	public IReadOnlyList<IDataPlayerRank> RanksData => null;

	public int DefaultLevelOpen => 0;

	public IReadOnlyList<string> DefaultCardIds => null;

	public IReadOnlyList<IDataResource> ResourceData => null;

	public IReadOnlyList<IDataDeckDefault> DefaultDeck => null;

	public int GetResourceStartValue(ConfigEnums.ResourceType type)
	{
		return 0;
	}

	public int GetExpToRank(int rank)
	{
		return 0;
	}

	public int GetExpSumToRank(int rank)
	{
		return 0;
	}

	public int ClampExpToRank(int exp, out int reachedRank)
	{
		reachedRank = default;
		return 0;
	}

	public int GetRank(int rank, int exp)
	{
		return 0;
	}

	public void UpdateConfig(bool strict)
	{
	}

	public IInAppProductsConfig CreateInAppProductsConfig()
	{
		return null;
	}

	public bool IsExternalShopAvailable(string productId, out IDataLootConfig bonus)
	{
		bonus = null;
		return false;
	}
}
