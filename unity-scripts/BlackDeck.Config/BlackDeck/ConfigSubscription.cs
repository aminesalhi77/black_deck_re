using System;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

namespace BlackDeck;

[Serializable]
public class ConfigSubscription : IConfigSubscription, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("Id")]
	private string id;

	[FromCsv("Priority")]
	[SerializeField]
	private int priority;

	[FromCsv("Icon")]
	[SerializeField]
	private string icon;

	[FromCsv("PurchaseOption1")]
	[SerializeField]
	private string purchaseOption1;

	[SerializeField]
	[FromCsv("PurchaseOption2")]
	private string purchaseOption2;

	[SerializeField]
	[FromCsv("IsInstantBattles")]
	private int isInstantBattles;

	[FromCsv("IsExclusiveAvatar")]
	[SerializeField]
	private int isExclusiveAvatar;

	[FromCsv("SkipTicketsPerDay")]
	[SerializeField]
	private int skipTicketsPerDay;

	[SerializeField]
	[FromCsv("AdTicketsPerDay")]
	private int adTicketsPerDay;

	[SerializeField]
	[FromCsv("FreeChipFactor")]
	private int freeChipFactor;

	[SerializeField]
	[FromCsv("CoinsBoost")]
	private float coinsBoost;

	[SerializeField]
	[FromCsv("XpBoost")]
	private float xpBoost;

	[SerializeField]
	[FromCsv("GuildCoinBoost")]
	private float guildCoinBoost;

	[FromCsv("FragmentRequestsBoost")]
	[SerializeField]
	private float fragmentRequestsBoost;

	[FromCsv("StaminaRegenerationBoost")]
	[SerializeField]
	private float staminaRegenerationBoost;

	[SerializeField]
	[FromCsv("IsPremiumLabel")]
	private int isPremiumLabel;

	private ObscuredInt _obscuredSkipTicketsPerDay;

	private ObscuredInt _obscuredAdTicketsPerDay;

	private ObscuredInt _obscuredFreeChipFactor;

	private ObscuredFloat _obscuredCoinsBoost;

	private ObscuredFloat _obscuredXpBoost;

	private ObscuredFloat _obscuredGuildCoinBoost;

	private ObscuredFloat _obscuredFragmentRequestsBoost;

	private ObscuredFloat _obscuredStaminaRegenerationBoost;

	public string Id => null;

	public int Priority => 0;

	public string Icon => null;

	public string PurchaseOption1 => null;

	public string PurchaseOption2 => null;

	public bool IsInstantBattles => false;

	public bool IsExclusiveAvatar => false;

	public bool IsPremiumLabel => false;

	public int SkipTicketsPerDay => 0;

	public int AdTicketsPerDay => 0;

	public int FreeChipFactor => 0;

	public float CoinsBoost => 0f;

	public float XpBoost => 0f;

	public float GuildCoinBoost => 0f;

	public float FragmentRequestsBoost => 0f;

	public float StaminaRegenerationBoost => 0f;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
