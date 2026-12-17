using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Config;

[CreateAssetMenu(fileName = "OffersDataConfig", menuName = "ScriptableObject/OffersDataConfig")]
internal class OffersDataConfig : BaseConfig, IConfigOffersData, IAutoConfigurable, ISerializationCallbackReceiver
{
	[SerializeField]
	[Space]
	[Header("Offers data config")]
	private int popUpShowCooldownMinutes;

	[SerializeField]
	private int xpBoostPopupShowCooldownMinutes;

	[SerializeField]
	private int showFirstPopUps;

	[SerializeField]
	private int showSecondPopUps;

	[SerializeField]
	private int showAfterPopUps;

	[SerializeField]
	private int showMainMenuOffers;

	[SerializeField]
	private int showGuildLobbyOffers;

	[Space]
	[SerializeField]
	private List<OfferConfig> offersItemsConfigs;

	[SerializeField]
	[HideInInspector]
	private List<OfferDynamicDataConfig> offerDynamicDataConfigs;

	private Dictionary<string, OfferConfig> _configsByID;

	private Dictionary<string, OfferConfig> _configsByProductID;

	private List<OfferConfig> _eventOffers;

	public int PopUpShowCooldownMinutes => 0;

	public int XpBoostPopupShowCooldownMinutes => 0;

	public int ShowFirstPopUps => 0;

	public int ShowSecondPopUps => 0;

	public int ShowAfterPopUps => 0;

	public int ShowMainMenuOffers => 0;

	public int ShowGuildLobbyOffers => 0;

	public IReadOnlyList<IOfferConfig> OffersItemsConfigs => null;

	public bool IsConfig(string id)
	{
		return false;
	}

	public bool IsConfigFromTriggerId(string triggerId)
	{
		return false;
	}

	public IOfferConfig GetConfig(string id)
	{
		return null;
	}

	public IOfferConfig GetConfigByProductId(string productId)
	{
		return null;
	}

	public IReadOnlyList<IOfferConfig> GetEventOffers()
	{
		return null;
	}

	public string GetOfferIdByProductId(string productId)
	{
		return null;
	}

	public void Initialize()
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	public void UpdateConfig(bool strict)
	{
	}
}
