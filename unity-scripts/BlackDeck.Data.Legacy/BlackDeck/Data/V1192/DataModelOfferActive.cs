using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck.Data.V1192;

[Serializable]
public sealed class DataModelOfferActive : DataModelOfferBase
{
	[JsonProperty("BoughtCount")]
	public int boughtCount { get; private set; }

	[JsonProperty("Weight")]
	public float weight { get; private set; }

	[JsonProperty("StartTime")]
	public long startTime { get; private set; }

	[JsonProperty("EndTime")]
	public long endTime { get; private set; }

	[JsonProperty("IsShowPopUp")]
	public bool isShowPopUp { get; private set; }

	[JsonProperty("IsBought")]
	public bool isBought { get; private set; }

	[JsonProperty("IsExpired")]
	public bool isExpired { get; private set; }

	[JsonProperty("IsAvailable")]
	public bool isCalendarAvailable { get; private set; }

	[JsonProperty("IsAlerts")]
	public bool isAlerts { get; private set; }

	public DataModelOfferActive()
	{
	}

	public DataModelOfferActive(string id, int boughtCount, float weight, long startTime, long endTime, bool isShowPopUp, bool isBought, bool isExpired, bool isCalendarAvailable, bool isAlerts, List<DataModelItem> items = null)
	{
	}
}
