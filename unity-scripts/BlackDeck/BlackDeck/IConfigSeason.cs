using UnityEngine;

namespace BlackDeck;

public interface IConfigSeason
{
	string[]? RelatedEvents { get; }

	string[] NewCards { get; }

	string[] OldPromoCards { get; }

	string[] HubPromoCards { get; }

	ISeasonCardSchedule SeasonCardSchedule { get; }

	string BackgroundImage { get; }

	string ParticlesTag { get; }

	Color BackLightColor { get; }

	void SetCardsAvailability(ISeasonCardSchedule schedule);
}
