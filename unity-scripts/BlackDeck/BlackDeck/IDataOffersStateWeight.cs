using System;

namespace BlackDeck;

public interface IDataOffersStateWeight
{
	float Weight { get; }

	DateTime TriggerDate { get; }
}
