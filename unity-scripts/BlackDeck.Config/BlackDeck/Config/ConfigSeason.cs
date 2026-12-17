using UnityEngine;

namespace BlackDeck.Config;

internal class ConfigSeason : BaseConfig, IConfigSeason, ISerializationCallbackReceiver
{
	[FromCsv("%RelatedEvents")]
	[SerializeField]
	public string[]? relatedEvents;

	[SerializeField]
	private SeasonCardSchedule seasonCardSchedule;

	[FromCsv("%NewCards")]
	[SerializeField]
	public string[] newCards;

	[SerializeField]
	[FromCsv("%OldPromoCards")]
	public string[] oldPromoCards;

	[FromCsv("%HubPromoCards")]
	[SerializeField]
	public string[] hubPromoCards;

	[SerializeField]
	[HideInInspector]
	private string relatedEventsRaw;

	[HideInInspector]
	[SerializeField]
	private string newCardsRaw;

	[HideInInspector]
	[SerializeField]
	private string oldPromoCardsRaw;

	[HideInInspector]
	[SerializeField]
	private string hubPromoCardsRaw;

	[SerializeField]
	[FromCsv("%BackgroundImage")]
	public string backgroundImage;

	[FromCsv("ParticlesTag")]
	[SerializeField]
	public string particlesTag;

	[FromCsv("BackLightColor")]
	[SerializeField]
	public Color backLightColor;

	public ISeasonCardSchedule SeasonCardSchedule => null;

	public string[]? RelatedEvents => null;

	public string[] NewCards => null;

	public string[] OldPromoCards => null;

	public string[] HubPromoCards => null;

	public string BackgroundImage => null;

	public string ParticlesTag => null;

	public Color BackLightColor => default;

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	public void Validate(string eventId)
	{
	}

	public void SetCardsAvailability(ISeasonCardSchedule schedule)
	{
	}
}
