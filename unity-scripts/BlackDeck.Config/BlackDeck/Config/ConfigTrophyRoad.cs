using UnityEngine;

namespace BlackDeck.Config;

internal class ConfigTrophyRoad : BaseConfig, IConfigTrophyRoad, ISerializationCallbackReceiver
{
	[SerializeField]
	[FromCsv("%BackgroundColor")]
	private Color backgroundColor;

	[SerializeField]
	[FromCsv("MainColor")]
	private Color mainColor;

	[FromCsv("ExtraColor1")]
	[SerializeField]
	private Color extraColor1;

	[SerializeField]
	[FromCsv("ExtraColor2")]
	private Color extraColor2;

	[FromCsv("%HubPanelColor")]
	[SerializeField]
	private Color hubPanelColor;

	[FromCsv("HubPatternColor")]
	[SerializeField]
	private Color hubPatternColor;

	[SerializeField]
	[FromCsv("HubLightColor")]
	private Color hubLightColor;

	[SerializeField]
	[FromCsv("HubParticleColor")]
	private Color hubParticleColor;

	[FromCsv("SpecialRewards")]
	[SerializeField]
	private int[] specialRewards;

	[SerializeField]
	[FromCsv("ProgressCurrency")]
	private string progressSoftCurrencyId;

	[FromCsv("HoursToCollectRewards")]
	[SerializeField]
	private int hoursToCollectRewards;

	[SerializeField]
	[HideInInspector]
	private string specialRewardsRaw;

	[SerializeField]
	private LootPackageConfig bonusLootConfig;

	public Color BackgroundColor => default;

	public Color MainColor => default;

	public Color ExtraColor1 => default;

	public Color ExtraColor2 => default;

	public Color HubPanelColor => default;

	public Color HubPatternColor => default;

	public Color HubLightColor => default;

	public Color HubParticleColor => default;

	public int[] SpecialRewards => null;

	public string ProgressSoftCurrencyId => null;

	public int HoursToCollectRewards => 0;

	public ILootPackage BonusLootConfig => null;

	public void Setup(LootPackageConfig lootConfig)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	public void Validate(string eventId)
	{
	}
}
