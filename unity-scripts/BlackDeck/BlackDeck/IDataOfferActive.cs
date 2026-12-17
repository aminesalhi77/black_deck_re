using System;

namespace BlackDeck;

public interface IDataOfferActive : IDataOfferBase
{
	int BoughtCount { get; }

	bool IsBought { get; }

	bool IsActive { get; }

	float Weight { get; }

	DateTime StartTime { get; }

	DateTime EndTime { get; }

	bool IsShowPopUp { get; }

	bool IsCalendarAvailable { get; }

	bool IsAlerts { get; }

	bool IsMultiSelected { get; set; }
}
